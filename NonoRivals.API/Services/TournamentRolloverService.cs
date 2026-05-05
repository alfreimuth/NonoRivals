using Microsoft.EntityFrameworkCore;
using NonoRivals.BL.Models.Players;
using NonoRivals.BL.Models.Tournaments;
using NonoRivals.PL.Data;
using NonoRivals.PL.Entities;

namespace NonoRivals.API.Services
{
    public interface ITournamentRolloverService
    {
        Task<TournamentRolloverResult> ProcessExpiredTournamentsAsync(CancellationToken cancellationToken = default);
    }

    public class TournamentRolloverService : ITournamentRolloverService
    {
        private readonly DbContextOptions<NonoRivalsEntities> _options;
        private readonly ILogger<TournamentRolloverService> _logger;

        public TournamentRolloverService(
            DbContextOptions<NonoRivalsEntities> options,
            ILogger<TournamentRolloverService> logger)
        {
            _options = options;
            _logger = logger;
        }

        public async Task<TournamentRolloverResult> ProcessExpiredTournamentsAsync(CancellationToken cancellationToken = default)
        {
            using var dc = new NonoRivalsEntities(_options);

            var now = DateTime.UtcNow;
            var expiredTournaments = await dc.tblTournaments
                .Include(t => t.Status)
                .Include(t => t.Players)
                .Include(t => t.PrizeSplits)
                .Where(t =>
                    t.EndDate <= now &&
                    (t.Status.Description == TournamentStatus.Open.ToString() ||
                     t.Status.Description == TournamentStatus.Active.ToString()))
                .OrderBy(t => t.AgeZipBracketId)
                .ThenBy(t => t.TAZBNumber)
                .ToListAsync(cancellationToken);

            if (expiredTournaments.Count == 0)
            {
                return new TournamentRolloverResult();
            }

            var expiredTournamentIds = expiredTournaments
                .Select(t => t.Id)
                .ToHashSet();

            var oldLeaderboardRows = await dc.tblLeaderboards
                .Where(l => expiredTournamentIds.Contains(l.TournamentId))
                .ToListAsync(cancellationToken);

            var subscriptionStatusLookup = await dc.tblSubscriptionStatuses
                .ToDictionaryAsync(s => s.Description, s => s.Id, cancellationToken);

            if (!subscriptionStatusLookup.TryGetValue(SubscriptionStatus.HoldingForTournament.ToString(), out var holdingStatusId))
                throw new Exception("Subscription status 'HoldingForTournament' not found.");

            if (!subscriptionStatusLookup.TryGetValue(SubscriptionStatus.Active.ToString(), out var activeStatusId))
                throw new Exception("Subscription status 'Active' not found.");

            var expiredPlayerIds = expiredTournaments
                .SelectMany(t => t.Players)
                .Select(p => p.Id)
                .Distinct()
                .ToList();

            var subscriptionsByPlayerId = await dc.tblSubscriptions
                .Where(s => expiredPlayerIds.Contains(s.PlayerId))
                .ToDictionaryAsync(s => s.PlayerId, cancellationToken);

            var playerTournamentLookup = expiredTournaments
                .SelectMany(t => t.Players.Select(p => new { p.Id, Tournament = t }))
                .GroupBy(x => x.Id)
                .ToDictionary(g => g.Key, g => g.First().Tournament);

            await using var transaction = await dc.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                int payoutsIssued = 0;
                decimal totalPaidOut = 0m;

                foreach (var tournament in expiredTournaments)
                {
                    var prizeSplits = tournament.PrizeSplits
                        .OrderBy(p => p.Place)
                        .Take(3)
                        .ToList();

                    var rankedRows = oldLeaderboardRows
                        .Where(l => l.TournamentId == tournament.Id)
                        .OrderByDescending(l => l.Score)
                        .ThenBy(l => l.PlayerId)
                        .ToList();

                    for (int i = 0; i < prizeSplits.Count && i < rankedRows.Count; i++)
                    {
                        decimal payoutAmount = Math.Round(
                            tournament.PoolValue * (prizeSplits[i].Percent / 100m),
                            2,
                            MidpointRounding.AwayFromZero);

                        if (payoutAmount <= 0)
                            continue;

                        var wallet = await GetOrCreateWalletAsync(dc, rankedRows[i].PlayerId, now, cancellationToken);
                        double amount = (double)payoutAmount;

                        wallet.Balance += amount;
                        wallet.LifetimeEarnings += amount;
                        wallet.LastUpdated = now;

                        payoutsIssued++;
                        totalPaidOut += payoutAmount;
                    }
                }

                int tournamentsCreated = 0;
                int playersReassigned = 0;
                var cycleStartUtc = TournamentSchedule.GetCurrentCycleStartUtc(now);
                var nextCycleStartUtc = cycleStartUtc.AddDays(14);

                var playersByBracket = new Dictionary<Guid, List<tblPlayer>>();

                foreach (var player in expiredTournaments
                             .SelectMany(t => t.Players)
                             .GroupBy(p => p.Id)
                             .Select(g => g.First()))
                {
                    if (player.PendingLeague.HasValue &&
                        player.PendingLeagueEffectiveDateUtc.HasValue &&
                        player.PendingLeagueEffectiveDateUtc.Value <= now &&
                        LeagueCatalog.IsValid(player.PendingLeague.Value))
                    {
                        player.League = player.PendingLeague.Value;
                        player.PendingLeague = null;
                        player.PendingLeagueEffectiveDateUtc = null;
                    }

                    if (player.AgeBracketId == null || player.ZipBracketId == null)
                        continue;

                    var targetBracket = await GetOrCreateAgeZipBracketAsync(
                        dc,
                        player.AgeBracketId.Value,
                        player.ZipBracketId.Value,
                        player.League,
                        cancellationToken);

                    player.AgeZipBracketId = targetBracket.Id;

                    if (!playersByBracket.TryGetValue(targetBracket.Id, out var bracketPlayers))
                    {
                        bracketPlayers = [];
                        playersByBracket[targetBracket.Id] = bracketPlayers;
                    }

                    bracketPlayers.Add(player);
                }

                foreach (var bracketGroup in playersByBracket)
                {
                    var bracketPlayers = bracketGroup.Value
                        .OrderBy(_ => Guid.NewGuid())
                        .ToList();

                    if (bracketPlayers.Count == 0)
                        continue;

                    var bracketId = bracketGroup.Key;

                    var targetBracketHistory = await dc.tblTournaments
                        .Include(t => t.PrizeSplits)
                        .Where(t => t.AgeZipBracketId == bracketId)
                        .OrderByDescending(t => TournamentSchedule.IsFullCycleTournament(t.StartDate, t.EndDate))
                        .ThenByDescending(t => t.TAZBNumber)
                        .ThenByDescending(t => t.CreatedOn)
                        .ToListAsync(cancellationToken);

                    var templateTournament = targetBracketHistory.FirstOrDefault()
                        ?? bracketPlayers
                            .Select(p => playerTournamentLookup[p.Id])
                            .OrderByDescending(t => TournamentSchedule.IsFullCycleTournament(t.StartDate, t.EndDate))
                            .ThenByDescending(t => t.TAZBNumber)
                            .ThenByDescending(t => t.CreatedOn)
                            .First();

                    var templateSplits = templateTournament.PrizeSplits
                        .OrderBy(p => p.Place)
                        .ToList();

                    if (templateSplits.Count == 0)
                    {
                        templateSplits =
                        [
                            new tblPrizeSplit { Place = 1, Percent = 45 },
                            new tblPrizeSplit { Place = 2, Percent = 10 },
                            new tblPrizeSplit { Place = 3, Percent = 5 }
                        ];
                    }

                    int nextTazbNumber = await dc.tblTournaments
                        .Where(t => t.AgeZipBracketId == bracketId)
                        .Select(t => t.TAZBNumber)
                        .DefaultIfEmpty(0)
                        .MaxAsync(cancellationToken);

                    int maxPlayers = templateTournament.MaxPlayers <= 0 ? 10 : templateTournament.MaxPlayers;
                    int tournamentCountNeeded = (int)Math.Ceiling(bracketPlayers.Count / (double)maxPlayers);
                    var freshTournaments = new List<tblTournament>(tournamentCountNeeded);

                    for (int i = 0; i < tournamentCountNeeded; i++)
                    {
                        var newTournament = new tblTournament
                        {
                            Id = Guid.NewGuid(),
                            AgeZipBracketId = bracketId,
                            TAZBNumber = nextTazbNumber + i + 1,
                            MaxPlayers = maxPlayers,
                            PoolValue = templateTournament.PoolValue,
                            TournamentStatusId = templateTournament.TournamentStatusId,
                            CreatedOn = now,
                            StartDate = cycleStartUtc,
                            EndDate = nextCycleStartUtc
                        };

                        dc.tblTournaments.Add(newTournament);
                        freshTournaments.Add(newTournament);
                        tournamentsCreated++;

                        foreach (var split in templateSplits)
                        {
                            dc.tblPrizeSplits.Add(new tblPrizeSplit
                            {
                                Id = Guid.NewGuid(),
                                TournamentId = newTournament.Id,
                                Place = split.Place,
                                Percent = split.Percent
                            });
                        }
                    }

                    for (int i = 0; i < bracketPlayers.Count; i++)
                    {
                        var player = bracketPlayers[i];
                        var assignedTournament = freshTournaments[i / maxPlayers];
                        var newLeaderboard = new tblLeaderboard
                        {
                            Id = Guid.NewGuid(),
                            PlayerId = player.Id,
                            TournamentId = assignedTournament.Id,
                            Score = 0
                        };

                        player.TournamentId = assignedTournament.Id;
                        player.LeaderboardId = newLeaderboard.Id;
                        player.CurrentTournamentScore = 0;

                        if (subscriptionsByPlayerId.TryGetValue(player.Id, out var subscription) &&
                            subscription.SubscriptionStatusId == holdingStatusId)
                        {
                            subscription.SubscriptionStatusId = activeStatusId;
                            subscription.StartDate = cycleStartUtc;
                            subscription.HoldUntil = null;
                        }

                        dc.tblLeaderboards.Add(newLeaderboard);
                        playersReassigned++;
                    }
                }

                dc.tblLeaderboards.RemoveRange(oldLeaderboardRows);
                dc.tblPrizeSplits.RemoveRange(expiredTournaments.SelectMany(t => t.PrizeSplits));
                dc.tblTournaments.RemoveRange(expiredTournaments);

                await dc.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                var result = new TournamentRolloverResult
                {
                    ExpiredTournamentsProcessed = expiredTournaments.Count,
                    PlayersReassigned = playersReassigned,
                    TournamentsCreated = tournamentsCreated,
                    PayoutsIssued = payoutsIssued,
                    TotalPaidOut = totalPaidOut
                };

                _logger.LogInformation(
                    "Tournament rollover processed {TournamentCount} tournaments, reassigned {PlayerCount} players, created {CreatedCount} tournaments, and paid out {PayoutCount} prizes totaling {TotalPaidOut}.",
                    result.ExpiredTournamentsProcessed,
                    result.PlayersReassigned,
                    result.TournamentsCreated,
                    result.PayoutsIssued,
                    result.TotalPaidOut);

                return result;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Tournament rollover failed.");
                throw;
            }
        }

        private static async Task<tblAgeZipBracket> GetOrCreateAgeZipBracketAsync(
            NonoRivalsEntities dc,
            Guid ageBracketId,
            Guid zipBracketId,
            int league,
            CancellationToken cancellationToken)
        {
            var ageZipBracket = await dc.tblAgeZipBrackets
                .FirstOrDefaultAsync(
                    b => b.AgeBracketId == ageBracketId &&
                         b.ZipBracketId == zipBracketId &&
                         b.League == league,
                    cancellationToken);

            if (ageZipBracket != null)
                return ageZipBracket;

            ageZipBracket = new tblAgeZipBracket
            {
                Id = Guid.NewGuid(),
                AgeBracketId = ageBracketId,
                ZipBracketId = zipBracketId,
                League = league
            };

            dc.tblAgeZipBrackets.Add(ageZipBracket);
            await dc.SaveChangesAsync(cancellationToken);

            return ageZipBracket;
        }

        private static async Task<tblWallet> GetOrCreateWalletAsync(
            NonoRivalsEntities dc,
            Guid playerId,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var wallet = await dc.tblWallets
                .FirstOrDefaultAsync(w => w.PlayerId == playerId, cancellationToken);

            if (wallet != null)
                return wallet;

            wallet = new tblWallet
            {
                Id = Guid.NewGuid(),
                PlayerId = playerId,
                Balance = 0,
                PendingEarnings = 0,
                LifetimeEarnings = 0,
                LastUpdated = now
            };

            dc.tblWallets.Add(wallet);
            return wallet;
        }
    }

    public class TournamentRolloverResult
    {
        public int ExpiredTournamentsProcessed { get; set; }
        public int PlayersReassigned { get; set; }
        public int TournamentsCreated { get; set; }
        public int PayoutsIssued { get; set; }
        public decimal TotalPaidOut { get; set; }
    }
}

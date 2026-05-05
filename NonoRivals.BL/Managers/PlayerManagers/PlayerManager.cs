using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Players;
using NonoRivals.BL.Models.Tournaments;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Managers
{
    public class LoginFailureException : Exception
    {
        public LoginFailureException() : base("Cannot log in with these credentials.") { }
        public LoginFailureException(string message) : base(message) { }
    }

    public class PlayerManager : GenericManager<tblPlayer>
    {
        public PlayerManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public PlayerManager(DbContextOptions<NonoRivalsEntities> options)
            : base(options) { }

        public static string GetHash(string password)
        {
            using var hasher = SHA1.Create();
            var hashbytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
        }

        public async Task<Guid> InsertAsync(Player player, bool rollback = false)
        {
            using var dc = new NonoRivalsEntities(options);

            tblPlayer row = Map<Player, tblPlayer>(player);

            if (row.Id == Guid.Empty)
                row.Id = Guid.NewGuid();

            row.password = GetHash(player.password);
            row.League = LeagueCatalog.IsValid(player.League) ? player.League : LeagueCatalog.Bronze;

            var ageBracket = await dc.tblAgeBrackets
                .FirstOrDefaultAsync(b => player.Age >= b.MinAge && player.Age <= b.MaxAge);

            if (ageBracket == null)
                throw new Exception($"No age bracket found for age {player.Age}.");

            var zipBracket = await dc.tblZipBrackets
                .FirstOrDefaultAsync(b => player.Zip >= b.MinZip && player.Zip <= b.MaxZip);

            if (zipBracket == null)
                throw new Exception($"No ZIP bracket found for ZIP {player.Zip}.");

            var ageZipBracket = await GetOrCreateAgeZipBracketAsync(dc, ageBracket.Id, zipBracket.Id, row.League);
            var nowUtc = DateTime.UtcNow;
            var holdingTournament = await GetOrCreateHoldingTournamentAsync(dc, ageZipBracket.Id, nowUtc);

            var leaderboard = new tblLeaderboard
            {
                Id = Guid.NewGuid(),
                PlayerId = row.Id,
                TournamentId = holdingTournament.Id,
                Score = row.CurrentTournamentScore
            };

            var wallet = new tblWallet
            {
                Id = Guid.NewGuid(),
                PlayerId = row.Id,
                Balance = 0,
                PendingEarnings = 0,
                LifetimeEarnings = 0,
                LastUpdated = nowUtc
            };

            var subscription = await CreateHoldingSubscriptionAsync(dc, row.Id, nowUtc);

            row.AgeBracketId = ageBracket.Id;
            row.ZipBracketId = zipBracket.Id;
            row.AgeZipBracketId = ageZipBracket.Id;
            row.TournamentId = holdingTournament.Id;
            row.LeaderboardId = leaderboard.Id;
            row.PendingLeague = null;
            row.PendingLeagueEffectiveDateUtc = null;

            player.AgeBracketId = row.AgeBracketId;
            player.ZipBracketId = row.ZipBracketId;
            player.AgeZipBracketId = row.AgeZipBracketId;
            player.TournamentId = row.TournamentId;
            player.LeaderboardId = row.LeaderboardId;
            player.League = row.League;
            player.PendingLeague = row.PendingLeague;
            player.PendingLeagueEffectiveDateUtc = row.PendingLeagueEffectiveDateUtc;

            dc.tblLeaderboards.Add(leaderboard);
            dc.tblWallets.Add(wallet);
            dc.tblSubscriptions.Add(subscription);
            dc.tblPlayers.Add(row);
            await dc.SaveChangesAsync();

            return row.Id;
        }

        public async Task<int> UpdateAsync(Player player, bool rollback = false)
        {
            tblPlayer row = Map<Player, tblPlayer>(player);
            return await base.UpdateAsync(row, null, rollback);
        }

        private static async Task<tblAgeZipBracket> GetOrCreateAgeZipBracketAsync(
            NonoRivalsEntities dc,
            Guid ageBracketId,
            Guid zipBracketId,
            int league)
        {
            var ageZipBracket = await dc.tblAgeZipBrackets
                .FirstOrDefaultAsync(b =>
                    b.AgeBracketId == ageBracketId &&
                    b.ZipBracketId == zipBracketId &&
                    b.League == league);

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
            await dc.SaveChangesAsync();

            return ageZipBracket;
        }

        private static async Task<tblTournament> GetOrCreateHoldingTournamentAsync(
            NonoRivalsEntities dc,
            Guid ageZipBracketId,
            DateTime nowUtc)
        {
            var cycleStartUtc = TournamentSchedule.GetCurrentCycleStartUtc(nowUtc);
            var holdUntilUtc = TournamentSchedule.GetNextCycleStartUtc(nowUtc);

            var tournaments = await dc.tblTournaments
                .Include(t => t.Players)
                .Include(t => t.Status)
                .Where(t =>
                    t.AgeZipBracketId == ageZipBracketId &&
                    t.PoolValue == 0 &&
                    t.EndDate == holdUntilUtc)
                .OrderBy(t => t.TAZBNumber)
                .ThenBy(t => t.CreatedOn)
                .ToListAsync();

            var availableTournament = tournaments.FirstOrDefault(t =>
                IsJoinableTournament(t) &&
                (t.Players?.Count ?? 0) < t.MaxPlayers);

            if (availableTournament != null)
                return availableTournament;

            var allBracketTournaments = await dc.tblTournaments
                .Where(t => t.AgeZipBracketId == ageZipBracketId)
                .OrderByDescending(t => t.TAZBNumber)
                .ThenByDescending(t => t.CreatedOn)
                .ToListAsync();

            var latestTournament = allBracketTournaments.FirstOrDefault();
            var templateTournament = allBracketTournaments
                .FirstOrDefault(t => TournamentSchedule.IsFullCycleTournament(t.StartDate, t.EndDate));

            var openStatusId = await dc.tblTournamentStatuses
                .Where(s => s.Description == TournamentStatus.Open.ToString())
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            if (openStatusId == Guid.Empty)
                throw new Exception("Tournament status 'Open' not found.");

            var newTournament = new tblTournament
            {
                Id = Guid.NewGuid(),
                AgeZipBracketId = ageZipBracketId,
                TAZBNumber = (latestTournament?.TAZBNumber ?? 0) + 1,
                MaxPlayers = templateTournament?.MaxPlayers ?? latestTournament?.MaxPlayers ?? 10,
                PoolValue = 0,
                TournamentStatusId = openStatusId,
                CreatedOn = nowUtc,
                StartDate = cycleStartUtc,
                EndDate = holdUntilUtc
            };

            dc.tblTournaments.Add(newTournament);
            await dc.SaveChangesAsync();

            return newTournament;
        }

        private static async Task<tblSubscription> CreateHoldingSubscriptionAsync(
            NonoRivalsEntities dc,
            Guid playerId,
            DateTime nowUtc)
        {
            var holdingStatusId = await dc.tblSubscriptionStatuses
                .Where(s => s.Description == SubscriptionStatus.HoldingForTournament.ToString())
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            if (holdingStatusId == Guid.Empty)
                throw new Exception("Subscription status 'HoldingForTournament' not found.");

            var holdUntilUtc = TournamentSchedule.GetNextCycleStartUtc(nowUtc);

            return new tblSubscription
            {
                Id = Guid.NewGuid(),
                PlayerId = playerId,
                SubscriptionStatusId = holdingStatusId,
                StartDate = holdUntilUtc,
                EndDate = null,
                AutoRenew = true,
                HoldUntil = holdUntilUtc,
                CreatedOn = nowUtc
            };
        }

        private static bool IsJoinableTournament(tblTournament tournament)
        {
            var status = tournament.Status?.Description;

            return string.Equals(status, TournamentStatus.Open.ToString(), StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(status, TournamentStatus.Active.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        public async Task<List<Player>> LoadAsync()
        {
            var rows = await base.LoadAsync();
            return rows.Select(e => Map<tblPlayer, Player>(e)).ToList();
        }

        public async Task<List<Player>> LoadAsync(Expression<Func<tblPlayer, bool>> predicate)
        {
            var rows = await base.LoadAsync(predicate);
            return rows.Select(e => Map<tblPlayer, Player>(e)).ToList();
        }

        public async Task<Player> LoadPlayerByIdAsync(Guid id)
        {
            tblPlayer row = await base.LoadByIdAsync(id);
            return Map<tblPlayer, Player>(row);
        }

        public async Task<bool> Login(Player user)
        {
            if (string.IsNullOrEmpty(user.Username))
                throw new LoginFailureException("Username was not entered.");

            if (string.IsNullOrEmpty(user.password))
                throw new LoginFailureException("Password was not entered.");

            using var dc = new NonoRivalsEntities(options);

            tblPlayer row = dc.tblPlayers.FirstOrDefault(u => u.Username == user.Username);

            if (row == null)
                throw new LoginFailureException("Username was not found.");

            if (row.password != GetHash(user.password))
                throw new LoginFailureException("Incorrect password.");

            user.Id = row.Id;
            user.Username = row.Username;

            return true;
        }
    }
}

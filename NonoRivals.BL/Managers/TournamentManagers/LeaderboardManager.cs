using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NonoRivals.PL.Entities;
using System.Linq.Expressions;

namespace NonoRivals.BL.Managers    
{
    public class LeaderboardManager : GenericManager<tblLeaderboard>
    {
        public LeaderboardManager(
            DbContextOptions<NonoRivalsEntities> options,
            ILogger<LeaderboardManager> logger) // ✅ FIXED
            : base(options, logger)
        {
        }

        public async Task<Guid> InsertAsync(Leaderboard leaderboard, bool rollback = false)
        {
            try
            {
                tblLeaderboard row = Map<Leaderboard, tblLeaderboard>(leaderboard);

                return await base.InsertAsync(
                    row,
                    e => e.PlayerId == leaderboard.PlayerId && e.TournamentId == leaderboard.TournamentId,
                    rollback);
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Leaderboard leaderboard, bool rollback = false)
        {
            try
            {
                tblLeaderboard current = await base.LoadByIdAsync(leaderboard.Id);

                tblLeaderboard row = Map<Leaderboard, tblLeaderboard>(leaderboard);

                Expression<Func<tblLeaderboard, bool>>? expression = null;

                if (current.PlayerId != leaderboard.PlayerId || current.TournamentId != leaderboard.TournamentId)
                {
                    expression = e =>
                        e.PlayerId == leaderboard.PlayerId &&
                        e.TournamentId == leaderboard.TournamentId &&
                        e.Id != leaderboard.Id;
                }

                return await base.UpdateAsync(row, expression, rollback);
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<Leaderboard>> LoadAsync(Guid? tournamentId = null, Guid? playerId = null)
        {
            try
            {
                List<Leaderboard> rows = new();

                Expression<Func<tblLeaderboard, bool>>? filter = null;

                if (tournamentId != null && playerId != null)
                    filter = l => l.TournamentId == tournamentId && l.PlayerId == playerId;
                else if (tournamentId != null)
                    filter = l => l.TournamentId == tournamentId;
                else if (playerId != null)
                    filter = l => l.PlayerId == playerId;

                (await base.LoadAsync(filter))
                    .ForEach(e => rows.Add(Map<tblLeaderboard, Leaderboard>(e)));

                return rows;
            }
            catch
            {
                throw;
            }
        }

        public async Task<Leaderboard> LoadLeaderboardByIdAsync(Guid id)
        {
            try
            {
                tblLeaderboard row = await base.LoadByIdAsync(id);
                return Map<tblLeaderboard, Leaderboard>(row);
            }
            catch
            {
                throw;
            }
        }

        public async Task<Leaderboard> LoadByTournamentIdAndPlayerIdAsync(Guid tournamentId, Guid playerId)
        {
            try
            {
                tblLeaderboard row =
                    (await base.LoadAsync(l => l.TournamentId == tournamentId && l.PlayerId == playerId))
                    .FirstOrDefault()
                    ?? throw new Exception("Not found");

                return Map<tblLeaderboard, Leaderboard>(row);
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetRankAsync(Guid tournamentId, Guid playerId)
        {
            try
            {
                List<tblLeaderboard> rows = await base.LoadAsync(l => l.TournamentId == tournamentId);

                tblLeaderboard playerRow = rows.FirstOrDefault(r => r.PlayerId == playerId)
                    ?? throw new Exception("Leaderboard entry not found for player in this tournament");

                int rank = 1 + rows.Count(r => r.Score > playerRow.Score);

                return rank;
            }
            catch
            {
                throw;
            }
        }
    }
}
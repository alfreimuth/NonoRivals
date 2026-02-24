namespace NonoRivals.BL
{
    public class LeaderboardManager : GenericManager<tblLeaderboard>
    {
        public LeaderboardManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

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
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Leaderboard leaderboard, bool rollback = false)
        {
            try
            {
                tblLeaderboard row = Map<Leaderboard, tblLeaderboard>(leaderboard);

                return await base.UpdateAsync(
                    row,
                    e => e.PlayerId == leaderboard.PlayerId && e.TournamentId == leaderboard.TournamentId && e.Id != leaderboard.Id,
                    rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Leaderboard>> LoadAsync(Guid? tournamentId = null, Guid? playerId = null)
        {
            try
            {
                List<Leaderboard> rows = new List<Leaderboard>();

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
            catch (Exception)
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
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Leaderboard> LoadByTournamentIdAndPlayerIdAsync(Guid tournamentId, Guid playerId)
        {
            try
            {
                tblLeaderboard row = (await base.LoadAsync(l => l.TournamentId == tournamentId && l.PlayerId == playerId))
                    .FirstOrDefault() ?? throw new Exception("Not found");

                return Map<tblLeaderboard, Leaderboard>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
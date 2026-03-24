namespace NonoRivals.BL
{
    public class PrizeSplitManager : GenericManager<tblPrizeSplit>
    {
        public PrizeSplitManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<List<PrizeSplit>> LoadByTournamentIdAsync(Guid tournamentId)
        {
            try
            {
                List<PrizeSplit> splits = new();

                (await base.LoadAsync(p => p.TournamentId == tournamentId))
                    .OrderBy(p => p.Place)
                    .ToList()
                    .ForEach(p => splits.Add(Map<tblPrizeSplit, PrizeSplit>(p)));

                return splits;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> ReplaceTournamentSplitsAsync(Guid tournamentId, List<PrizeSplit> splits, bool rollback = false)
        {
            try
            {
                int results = 0;

                using (NonoRivalsEntities dc = new NonoRivalsEntities(options))
                {
                    IDbContextTransaction? transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    var existing = dc.Set<tblPrizeSplit>().Where(p => p.TournamentId == tournamentId).ToList();
                    dc.Set<tblPrizeSplit>().RemoveRange(existing);

                    foreach (var s in splits)
                    {
                        tblPrizeSplit row = Map<PrizeSplit, tblPrizeSplit>(s);
                        row.Id = Guid.NewGuid();
                        row.TournamentId = tournamentId;
                        dc.Set<tblPrizeSplit>().Add(row);
                    }

                    results = dc.SaveChanges();

                    if (rollback) transaction?.Rollback();
                }

                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
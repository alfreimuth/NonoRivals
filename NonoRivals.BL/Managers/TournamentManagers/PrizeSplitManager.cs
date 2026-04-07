using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Tournaments;
using NonoRivals.PL.Entities;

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
            catch
            {
                throw;
            }
        }

        public async Task<int> ReplaceTournamentSplitsAsync(
            NonoRivalsEntities dc,
            Guid tournamentId,
            List<PrizeSplit> splits)
        {
            try
            {
                var existing = dc.Set<tblPrizeSplit>()
                                 .Where(p => p.TournamentId == tournamentId)
                                 .ToList();

                dc.Set<tblPrizeSplit>().RemoveRange(existing);

                foreach (var s in splits)
                {
                    tblPrizeSplit row = Map<PrizeSplit, tblPrizeSplit>(s);
                    row.Id = Guid.NewGuid();
                    row.TournamentId = tournamentId;
                    dc.Set<tblPrizeSplit>().Add(row);
                }

                return await dc.SaveChangesAsync();
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> ReplaceTournamentSplitsAsync(Guid tournamentId, List<PrizeSplit> splits, bool rollback = false)
        {
            try
            {
                using NonoRivalsEntities dc = new NonoRivalsEntities(options);
                IDbContextTransaction? transaction = null;

                if (rollback)
                    transaction = await dc.Database.BeginTransactionAsync();

                int results = await ReplaceTournamentSplitsAsync(dc, tournamentId, splits);

                if (rollback)
                    await transaction!.RollbackAsync();
                else if (transaction != null)
                    await transaction.CommitAsync();

                return results;
            }
            catch
            {
                throw;
            }
        }
    }
}
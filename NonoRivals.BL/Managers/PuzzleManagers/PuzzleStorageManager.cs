
using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class PuzzleStorageManager : GenericManager<tblPuzzleStorage>
    {
        public PuzzleStorageManager(DbContextOptions<NonoRivalsEntities> options, ILogger logger) : base(options, logger) { }
        public async Task<Guid> InsertAsync(PuzzleStorage puzzlestorage, bool rollback = false)
        {
            try
            {
                tblPuzzleStorage row = Map<PuzzleStorage, tblPuzzleStorage>(puzzlestorage);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(PuzzleStorage puzzlestorage, bool rollback = false)
        {
            try
            {
                tblPuzzleStorage row = Map<PuzzleStorage, tblPuzzleStorage>(puzzlestorage);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<PuzzleStorage>> LoadAsync()
        {
            try
            {
                List<PuzzleStorage> rows = new List<PuzzleStorage>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblPuzzleStorage, PuzzleStorage>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

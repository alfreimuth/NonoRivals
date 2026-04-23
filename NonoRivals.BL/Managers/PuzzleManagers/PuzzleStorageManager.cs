
using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class PuzzleStorageManager : GenericManager<tblPuzzleStorage>
    {
        private readonly ILogger<PuzzleStorageManager> _logger;
        private readonly PuzzleManager _puzzleManager;
        private readonly GridManager _gridManager;

        public PuzzleStorageManager(
            DbContextOptions<NonoRivalsEntities> options,
            ILogger<PuzzleStorageManager> logger,
            PuzzleManager puzzleManager,
            GridManager gridManager
        ) : base(options, logger)
        {
            _logger = logger;
            _puzzleManager = puzzleManager;
            _gridManager = gridManager;
        }
        public static int ToId(Difficulty diff) => (int)diff;

        public static Difficulty ToEnum(int id) => (Difficulty)id;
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
        public async Task<PuzzleStorage> GetOrCreateAsync(Guid playerId, Difficulty difficulty)
        {
            var existing = await GetActivePuzzleAsync(playerId, difficulty);
            if (existing != null)
                return existing;

            // 1. Insert grid
            var gridModel = _gridManager.CreateGrid();
            var gridId = await _gridManager.InsertAsync(gridModel, difficulty);

            // 2. Insert puzzle (no StorageId needed anymore)
            var puzzleModel = _puzzleManager.CreatePuzzle(difficulty);
            puzzleModel.Id = Guid.NewGuid();

            tblPuzzle puzzleEntity = Map<Puzzle, tblPuzzle>(puzzleModel);
            puzzleEntity.Id = puzzleModel.Id;
            puzzleEntity.GridId = gridId;
            puzzleEntity.DifficultyId = (int)difficulty;

            await _puzzleManager.InsertAsync(puzzleEntity);

            // 3. Insert storage pointing to the puzzle
            var storage = new PuzzleStorage
            {
                Id = Guid.NewGuid(),
                PlayerId = playerId,
                PuzzleId = puzzleModel.Id,
                DifficultyId = (int)difficulty,
                IsActive = true
            };
            await InsertAsync(storage);

            return storage;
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
        public async Task<PuzzleStorage> getPuzzleByIdAsync(Guid id)
        {
            try
            {
                tblPuzzleStorage row = await base.LoadByIdAsync(id);
                return Map<tblPuzzleStorage, PuzzleStorage>(row);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<PuzzleStorage?> GetActivePuzzleAsync(Guid playerId, Difficulty difficulty)
        {
            var entity = (await base.LoadAsync(p =>
                p.PlayerId == playerId &&
                p.DifficultyId == ToId(difficulty) &&
                p.IsActive))
                .FirstOrDefault();

            return entity == null ? null : Map<tblPuzzleStorage, PuzzleStorage>(entity);
        }
    }
}

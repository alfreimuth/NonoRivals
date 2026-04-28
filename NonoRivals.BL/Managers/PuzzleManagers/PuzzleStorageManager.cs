using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.PL.Data;

namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class PuzzleStorageManager : GenericManager<tblPuzzleStorage>
    {
        private readonly ILogger _logger;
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

        public PuzzleStorageManager(
            DbContextOptions<NonoRivalsEntities> options,
            ILogger logger)
            : base(options, logger)
        {
            _logger = logger;

            var puzzleLogger = LoggerFactory.Create(builder => { })
                .CreateLogger<PuzzleManager>();

            _puzzleManager = new PuzzleManager(options, puzzleLogger);
            _gridManager = new GridManager(10, options, logger);
        }

        public static int ToId(Difficulty diff) => (int)diff;
        public static Difficulty ToEnum(int id) => (Difficulty)id;

        public async Task<Guid> InsertAsync(PuzzleStorage puzzlestorage, bool rollback = false)
        {
            tblPuzzleStorage row = Map<PuzzleStorage, tblPuzzleStorage>(puzzlestorage);
            return await base.InsertAsync(row, null, rollback);
        }

        public async Task<int> UpdateAsync(PuzzleStorage puzzlestorage, bool rollback = false)
        {
            tblPuzzleStorage row = Map<PuzzleStorage, tblPuzzleStorage>(puzzlestorage);
            return await base.UpdateAsync(row, null, rollback);
        }

        public async Task<PuzzleStorage> GetOrCreateAsync(Guid playerId, Difficulty difficulty)
        {
            var existing = await GetActivePuzzleAsync(playerId, difficulty);

            if (existing != null)
            {
                bool valid = await PuzzleHasCellsAsync(existing.PuzzleId);

                if (valid)
                    return existing;

                existing.IsActive = false;
                await UpdateAsync(existing);
            }

            int size = difficulty switch
            {
                Difficulty.Practice => 10,
                Difficulty.Easy => 15,
                Difficulty.Normal => 20,
                Difficulty.Hard => 30,
                _ => 10
            };

            var gridManager = new GridManager(size, options, _logger);

            var gridModel = gridManager.CreateGrid();
            var gridId = await gridManager.InsertAsync(gridModel, difficulty);

            var puzzleId = Guid.NewGuid();

            var puzzleEntity = new tblPuzzle
            {
                Id = puzzleId,
                GridId = gridId,
                DifficultyId = ToId(difficulty),
                PuzzleErrors = 0,
                PuzzleScore = 0,
                IsChecked = false
            };

            await _puzzleManager.InsertAsync(puzzleEntity);

            var storage = new PuzzleStorage
            {
                Id = Guid.NewGuid(),
                PlayerId = playerId,
                PuzzleId = puzzleId,
                DifficultyId = ToId(difficulty),
                IsActive = true,

                FilledCells = "",
                MarkedCells = "",
                Mistakes = 0,
                CurrentScore = size switch
                {
                    10 => 10,
                    15 => 60,
                    20 => 180,
                    30 => 450,
                    _ => 10
                }
            };

            await InsertAsync(storage);

            return storage;
        }

        private async Task<bool> PuzzleHasCellsAsync(Guid puzzleId)
        {
            using var dc = new NonoRivalsEntities(options);

            var puzzle = await dc.tblPuzzles
                .Include(p => p.Grid)
                .ThenInclude(g => g.Cells)
                .FirstOrDefaultAsync(p => p.Id == puzzleId);

            return puzzle?.Grid?.Cells != null && puzzle.Grid.Cells.Any();
        }

        public async Task SaveProgressAsync(
            Guid puzzleId,
            string filledCells,
            string markedCells,
            int mistakes,
            int currentScore)
        {
            using var dc = new NonoRivalsEntities(options);

            var storage = await dc.tblPuzzleStorages
                .FirstOrDefaultAsync(p => p.PuzzleId == puzzleId && p.IsActive);

            if (storage == null)
                return;

            storage.FilledCells = filledCells;
            storage.MarkedCells = markedCells;
            storage.Mistakes = mistakes;
            storage.CurrentScore = currentScore;

            await dc.SaveChangesAsync();
        }

        public async Task<PuzzleStorage?> GetByPuzzleIdAsync(Guid puzzleId)
        {
            var entity = (await base.LoadAsync(p =>
                p.PuzzleId == puzzleId &&
                p.IsActive))
                .FirstOrDefault();

            return entity == null
                ? null
                : Map<tblPuzzleStorage, PuzzleStorage>(entity);
        }

        public async Task<List<PuzzleStorage>> LoadAsync()
        {
            List<PuzzleStorage> rows = new();

            (await base.LoadAsync())
                .ForEach(e => rows.Add(Map<tblPuzzleStorage, PuzzleStorage>(e)));

            return rows;
        }

        public async Task<PuzzleStorage> getPuzzleByIdAsync(Guid id)
        {
            var row = await base.LoadByIdAsync(id);
            return Map<tblPuzzleStorage, PuzzleStorage>(row);
        }

        public async Task<PuzzleStorage?> GetActivePuzzleAsync(Guid playerId, Difficulty difficulty)
        {
            var entity = (await base.LoadAsync(p =>
                p.PlayerId == playerId &&
                p.DifficultyId == ToId(difficulty) &&
                p.IsActive))
                .FirstOrDefault();

            return entity == null
                ? null
                : Map<tblPuzzleStorage, PuzzleStorage>(entity);
        }
    }
}
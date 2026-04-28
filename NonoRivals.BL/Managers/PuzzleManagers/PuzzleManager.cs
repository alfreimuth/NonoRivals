using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.PL.Entities;

namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class PuzzleManager : GenericManager<tblPuzzle>
    {
        private readonly ClueManager _clueManager;

        public PuzzleManager(
            DbContextOptions<NonoRivalsEntities> options,
            ILogger<PuzzleManager> logger)
            : base(options, logger)
        {
            _clueManager = new ClueManager();
        }

        public static int ToId(Difficulty diff) => (int)diff;

        public static Difficulty ToEnum(int id) => (Difficulty)id;

        public Puzzle CreatePuzzle(Difficulty difficulty)
        {
            int size = difficulty switch
            {
                Difficulty.Practice => 10,
                Difficulty.Easy => 15,
                Difficulty.Normal => 20,
                Difficulty.Hard => 30,
                _ => 10
            };

            var gridManager = new GridManager(size);

            var puzzle = new Puzzle
            {
                Id = Guid.NewGuid(),
                Difficulty = difficulty,
                PuzzleErrors = 0,
                PuzzleScore = 0,
                IsChecked = false,
                Grid = gridManager.CreateGrid()
            };

            puzzle.ColumnClues = _clueManager.CountClueValues(puzzle.Grid.Cells, true);
            puzzle.RowClues = _clueManager.CountClueValues(puzzle.Grid.Cells, false);

            return puzzle;
        }

        public async Task<Guid> InsertAsync(tblPuzzle puzzle, bool rollback = false)
        {
            if (puzzle.Id == Guid.Empty)
                puzzle.Id = Guid.NewGuid();

            using var dc = new NonoRivalsEntities(options);

            dc.tblPuzzles.Add(puzzle);
            await dc.SaveChangesAsync();

            return puzzle.Id;
        }
    }
}
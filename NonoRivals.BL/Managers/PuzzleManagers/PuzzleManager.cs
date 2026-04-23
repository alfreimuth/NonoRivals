using Microsoft.EntityFrameworkCore;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.PL.Entities;
using System.Linq.Expressions;

namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class PuzzleManager(int Size) //: GenericManager<tblPuzzle>
    {
        private readonly GridManager _gridManager;
        private readonly ClueManager _clueManager;

        public PuzzleManager(DbContextOptions<NonoRivalsEntities> options)
            : base(options)
        {
            _gridManager = new GridManager(0); // size will be passed per call
            _clueManager = new ClueManager();
        }
        public static int ToId(Difficulty diff) => (int)diff;

        public static Difficulty ToEnum(int id) => (Difficulty)id;

        // PURE GENERATION (no DB)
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
                Id = Guid.NewGuid(),              // IMPORTANT
                Difficulty = difficulty,         // OK for UI
                PuzzleErrors = 0,
                PuzzleScore = 0,
                IsChecked = false,
                Grid = gridManager.CreateGrid()
            };

            puzzle.ColumnClues = _clueManager.CountClueValues(puzzle.Grid.Cells, true);
            puzzle.RowClues = _clueManager.CountClueValues(puzzle.Grid.Cells, false);

            return puzzle;
        }

        //public async Task<List<Puzzle>> LoadAsync()
        //{
        //    try
        //    {
        //        List<Puzzle> rows = new();
        //        (await base.LoadAsync())
        //            .ForEach(e => rows.Add(Map<tblPuzzle, Puzzle>(e)));
        //        return rows;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }


        //}
    }
}
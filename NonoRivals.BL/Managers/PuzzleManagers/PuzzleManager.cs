using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class PuzzleManager(int Size) //: GenericManager<tblPuzzle>
    {
        private readonly GridManager _gridManager = new GridManager(Size);
        private readonly ClueManager _clueManager = new ClueManager();

        public Puzzle CreatePuzzle()
        {
            var puzzle = new Puzzle();
            puzzle.Grid = _gridManager.CreateGrid(); // Make grid

            puzzle.ColumnClues = _clueManager.CountClueValues(puzzle.Grid.Cells, true); // Make column clues
            puzzle.RowClues = _clueManager.CountClueValues(puzzle.Grid.Cells, false); // Make row clues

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

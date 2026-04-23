using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class PuzzleManager(int Size) : GenericManager<tblPuzzle>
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

        

        public async Task<Guid> InsertAsync(Puzzle puzzle, bool rollback = false)
        {
            try
            {
                tblPuzzle row = Map<Puzzle, tblPuzzle>(puzzle);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Puzzle puzzle, bool rollback = false)
        {
            try
            {
                tblPuzzle row = Map<Puzzle, tblPuzzle>(puzzle);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Puzzle>> LoadAsync()
        {
            try
            {
                List<Puzzle> rows = new();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblPuzzle, Puzzle>(e)));
                return rows;
            }
            catch (Exception)
            {

                throw;
            }


        }

        public async Task<Puzzle> LoadByIdAsync(Guid id)
        {
            try
            {
                Expression<Func<tblPuzzle, object>>[] includeProperties = new Expression<Func<tblPuzzle, object>>[3];
                includeProperties[0] = x => x.PuzzleErrors;
                includeProperties[1] = x => x.PuzzleScore;
                includeProperties[2] = x => x.Grid;
                includeProperties[3] = x => x.RowClues;
                includeProperties[4] = x => x.ColumnClues;

                List<tblPuzzle> rows = await base.LoadAsync(e => e.Id == id, includeProperties);
                if (rows[0] != null)
                {
                    Puzzle puzzle = Map<tblPuzzle, Puzzle>(rows[0]);
                    //puzzle.RowClues = ConvertClues(rows[0].RowClues);
                    //puzzle.ColumnClues = ConvertClues(rows[0].ColumnClues);
                    return puzzle;
                }
                else
                    throw new Exception("No row");

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}


using NonoRivals.BL.Models.Puzzles;
namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class GridManager
    {
        private readonly CellManager _cellManager = new CellManager();

        private int GridSize;

        //Need a field to define size of Grid based on what the player clicks (10x10, 15x15, etc.)
        public GridManager(int GridSize)
        {
            this.GridSize = GridSize;
        }

        public Grid CreateGrid()
        {
            var grid = new Grid()
            {
                Cells = new Cell[GridSize, GridSize],
            };

            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    // Apply diagonal pattern: filled cells where row == column
                    int value = (r == c) ? 1 : 0;
                    grid.Cells[r, c] = _cellManager.CreateCell(r, c, value);
                }
            }

            return grid;
        }
    }
}

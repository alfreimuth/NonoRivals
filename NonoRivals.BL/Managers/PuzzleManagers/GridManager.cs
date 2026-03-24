
using NonoRivals.BL.Models.Puzzles;
namespace NonoRivals.BL.Managers.PuzzleManagers
{
    public class GridManager
    {
        private readonly CellManager _cellManager = new CellManager();
        private readonly Random _random = new Random();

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

            // Generate random pattern with 30-40% fill rate for balanced puzzles
            double fillProbability = _random.NextDouble() * 0.1 + 0.3; // Between 30% and 40%

            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    // Randomly decide if cell should be filled
                    int value = _random.NextDouble() < fillProbability ? 1 : 0;
                    grid.Cells[r, c] = _cellManager.CreateCell(r, c, value);
                }
            }

            return grid;
        }
    }
}

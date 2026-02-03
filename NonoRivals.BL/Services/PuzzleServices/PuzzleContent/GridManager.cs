namespace NonoRivals.BL.Services.PuzzleServices.PuzzleContent
{
    public class GridManager
    {
        private readonly CellManager _cellManager = new CellManager();
        private readonly ClueManager _clueManager = new ClueManager();
        //Need a field to define size of Grid based on what the player clicks (10x10, 15x15, etc.)

        public Grid CreateGrid(int length)
        {
            var grid = new Grid()
            {
                Cells = new Cell[length, length],
            };

            // Make it
            for (int r = 0; r < length; r++)
            {
                for (int c = 0; c < length; c++)
                {
                    grid.Cells[r, c] = _cellManager.CreateCell(r,c);
                }
            }

            // Clues
            grid.RowClues = _clueManager.CountClueValues(grid.Cells, true);
            grid.ColumnClues = _clueManager.CountClueValues(grid.Cells, false);

            return grid;
        }
    }
}

//using NonoRivals.BL.Models.Puzzles;
//namespace NonoRivals.BL.Services.PuzzleServices.PuzzleContent
//{
//    public class GridManager
//    {
//        private readonly CellManager _cellManager = new CellManager();
//        private readonly ClueManager _clueManager = new ClueManager();

//        private int GridSize;

//        //Need a field to define size of Grid based on what the player clicks (10x10, 15x15, etc.)
//        public GridManager(int GridSize)
//        {
//            this.GridSize = GridSize;
//        }

//        public Grid CreateGrid()
//        {
//            var grid = new Grid()
//            {
//                Cells = new Cell[GridSize, GridSize],
//            };
                         
//            for (int r = 0; r < GridSize; r++)
//            {
//                for (int c = 0; c < GridSize; c++)
//                {
//                    grid.Cells[r, c] = _cellManager.CreateCell(r, c);
//                }
//            }

//            grid.RowClues = _clueManager.CountClueValues(grid.Cells, true);
//            grid.ColumnClues = _clueManager.CountClueValues(grid.Cells, false);

//            return grid;
//        }
//    }
//}

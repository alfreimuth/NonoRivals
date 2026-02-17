//using NonoRivals.BL.Services.PuzzleServices.PuzzleContent;

//namespace NonoRivals.BL.Tests
//{
//    [TestClass]
//    public sealed class utGridManager
//    {
//        private void RandomizeGrid(Cell[,] cells, int seed = 0)
//        {
//            var rand = seed == 0 ? new Random() : new Random(seed);
//            int size = cells.GetLength(0);

//            for (int r = 0; r < size; r++)
//            {
//                for (int c = 0; c < size; c++)
//                {
//                    cells[r, c].Value = rand.Next(0, 2); // 0 or 1
//                }
//            }
//        }

//        public void utCreate(int size)
//        {
//            GridManager gridManager = new GridManager(size);
//            Grid grid = gridManager.CreateGrid();

//            RandomizeGrid(grid.Cells);

//            var clueManager = new ClueManager();

//            grid.RowClues = new ClueManager().CountClueValues(grid.Cells, true);
//            grid.ColumnClues = new ClueManager().CountClueValues(grid.Cells, false);

//            Console.WriteLine(grid.ToString());

//        }

//        [TestMethod]
//        public void utCreate10()
//        {
//            utCreate(10);

//        }

//        [TestMethod]
//        public void utCreate15()
//        {
//            utCreate(15);
//        }

//        [TestMethod]
//        public void utCreate30()
//        {
//            utCreate(30);
//        }
//    }
//}

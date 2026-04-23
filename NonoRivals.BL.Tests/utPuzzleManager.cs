//using NonoRivals.BL.Managers.PuzzleManagers;

//namespace NonoRivals.BL.Tests
//{
//    [TestClass]
//    public sealed class utPuzzleManager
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
//            PuzzleManager puzzleManager = new(size);

//            Puzzle puzzle = puzzleManager.CreatePuzzle();

//            RandomizeGrid(puzzle.Grid.Cells);

//            var clueManager = new ClueManager();
//            puzzle.RowClues = clueManager.CountClueValues(puzzle.Grid.Cells, true); // Make column clues
//            puzzle.ColumnClues = clueManager.CountClueValues(puzzle.Grid.Cells, false);

//            Console.WriteLine(puzzle.ToString());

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

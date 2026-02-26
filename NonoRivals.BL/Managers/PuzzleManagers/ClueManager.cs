//using NonoRivals.BL.Models.Puzzles;
//namespace NonoRivals.BL.Services.PuzzleServices.PuzzleContent
//{
//    public class ClueManager
//    {
//        public List<Clue> CountClueValues(Cell[,] cells, bool byRow)
//        {
//            int length = cells.GetLength(0);
//            var clues = new List<Clue>();

//            for (int i = 0; i < length; i++)
//            {
//                var values = new List<int>();
//                int count = 0;

//                for (int j = 0; j < length; j++)
//                {
//                    var cell = byRow ? cells[i, j] : cells[j, i];

//                    if (cell.Value == 1)
//                    {
//                        count++;
//                    }
//                    else
//                    {
//                        if (count > 0)
//                        {
//                            values.Add(count);
//                            count = 0;
//                        }
//                    }
//                }

//                if (count > 0)
//                    values.Add(count);

//                if (values.Count == 0)
//                    values.Add(0);

//                clues.Add(new Clue
//                {
//                    Index = i,
//                    Values = values
//                });
//            }

//            return clues;
//        }
//    }
//}

namespace NonoRivals.BL.Models.Puzzles
{
    public class Puzzle
    {
        public Guid Id { get; set; }
        public enum CompletionStatus
        {
            incomplete,
            complete
        }
        public bool IsChecked { get; set; } = false;
        public int PuzzleErrors { get; set; }
        public int PuzzleScore { get; set; }
        public Grid? Grid { get; set; }
        public List<Clue> RowClues { get; set; }
        public List<Clue> ColumnClues { get; set; }


        // For testing
        public override string ToString()
        {
            int size = Grid.Cells.GetLength(0);
            var sb = new StringBuilder();

            int maxColumnClueHeight = ColumnClues.Max(c => c.Values.Count);
            int maxRowClueWidth = RowClues
                .Select(rc => string.Join(",", rc.Values).Length)
                .Max();

            for (int clueRow = 0; clueRow < maxColumnClueHeight; clueRow++)
            {
                sb.Append(new string(' ', maxRowClueWidth + 1));

                for (int col = 0; col < size; col++)
                {
                    var clues = ColumnClues[col].Values;
                    int offset = maxColumnClueHeight - clues.Count;
                    string value = clueRow < offset ? " " : clues[clueRow - offset].ToString();
                    sb.Append(value.PadLeft(3));
                }

                sb.AppendLine();
            }

            for (int r = 0; r < size; r++)
            {
                string rowClue = string.Join(",", RowClues[r].Values)
                    .PadLeft(maxRowClueWidth);

                sb.Append(rowClue);
                sb.Append(" ");

                for (int c = 0; c < size; c++)
                {
                    sb.Append(Grid.Cells[r, c].Value == 1 ? " ██" : " . ");
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

    }
}

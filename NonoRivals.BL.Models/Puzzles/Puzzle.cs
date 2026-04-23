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
        public Difficulty Difficulty { get; set; }
        public Grid? Grid { get; set; }
        public List<Clue> RowClues { get; set; }
        public List<Clue> ColumnClues { get; set; }


       

    }
}

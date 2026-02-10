namespace NonoRivals.BL.Models.Puzzles
{
    public class Puzzle //Should have difficulty level, Completetion Status, Grid, Error Count, Current Score
    {
        public Guid Id { get; set; }
        public enum CompletionStatus {
            incomplete,
            complete
        }
        public bool IsChecked { get; set; } = false;
        public int PuzzleErrors { get; set; }
        public int PuzzleScore { get; set; }
        public Grid Grid { get; set; }
    }
}

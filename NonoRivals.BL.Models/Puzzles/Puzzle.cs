namespace NonoRivals.BL.Models.Puzzles
{
    public class Puzzle //Should have difficulty level, Completetion Status, Grid, Error Count, Current Score
    {
        public Guid Id { get; set; }
        public int CompletionStatus { get; set; }
        public int PuzzleErrors { get; set; }
        public int PuzzleScore { get; set; }
        public Grid Grid { get; set; }
    }
}

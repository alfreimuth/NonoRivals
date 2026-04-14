namespace NonoRivals.BL.Models.Puzzles
{
    public class PuzzleStorage
    {
        public Guid UserId { get; set; }
        public Guid PuzzleId { get; set; }
        public List<Puzzle>? Puzzles { get; set; }
    }
}

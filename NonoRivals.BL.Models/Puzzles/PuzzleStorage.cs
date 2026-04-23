namespace NonoRivals.BL.Models.Puzzles
{
    public class PuzzleStorage
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }

        public Guid PuzzleId { get; set; }
        public int DifficultyId { get; set; }

        public bool IsActive { get; set; }
    }
}

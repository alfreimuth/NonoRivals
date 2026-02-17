namespace NonoRivals.BL.Models.Puzzles
{
    public class Clue
    {
        public Guid Id { get; set; }
        public Guid GridId { get; set; }
        public int Index { get; set; }
        public string ClueType { get; set; } //Column or Row
        public required List<string> Values { get; set; } //Set for string so that they can be held like "1, 2" or "3, 1, 1" easy to parse back.
    }
}

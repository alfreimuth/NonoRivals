namespace NonoRivals.BL.Models.Brackets
{
    public class AgeZipBracket
    {
        public Guid Id { get; set; }
        public Guid AgeBracketId { get; set; }
        public Guid ZipBracketId { get; set; }
        public int League { get; set; }
        public List<Guid> PlayerIds { get; set; } = new();
    }
}

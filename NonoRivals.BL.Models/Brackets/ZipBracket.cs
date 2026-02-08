namespace NonoRivals.BL.Models.Brackets
{
    public class ZipBracket
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int MinZip { get; set; }
        public int MaxZip { get; set; }
        public List<Guid> PlayerIds { get; set; } = new();
    }
}

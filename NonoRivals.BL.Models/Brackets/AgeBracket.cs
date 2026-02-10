namespace NonoRivals.BL.Models.Brackets
{
    public class AgeBracket
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        public List<Guid> PlayerIds { get; set; } = new();
    }
}

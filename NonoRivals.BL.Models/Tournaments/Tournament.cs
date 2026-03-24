namespace NonoRivals.BL.Models.Tournaments
{
    public class Tournament
    {
        public Guid Id { get; set; }
        public Guid AgeZipBracketId { get; set; }
        public int MaxPlayers { get; set; } = 10;
        public decimal PoolValue { get; set; }
        public int TAZBNumber { get; set; }
        public List<PrizeSplit> Prizes { get; set; } = new();
        public TournamentStatus Status { get; set; } = TournamentStatus.Open;
        public List<Guid> PlayerIds { get; set; } = new();
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}

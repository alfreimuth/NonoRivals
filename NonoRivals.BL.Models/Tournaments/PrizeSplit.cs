namespace NonoRivals.BL.Models.Tournaments
{
    public class PrizeSplit
    {
        public int Place { get; set; }
        public decimal Percent { get; set; }
        public Guid Id { get; set; }
        public Guid TournamentId { get; set; }
    }
}

namespace NonoRivals.BL.Models.Tournaments
{
    public class TournamentPrize
    {
        public Guid Id { get; set; }
        public Guid DivisionId { get; set; }
        public int Place { get; set; }
        public decimal Percent { get; set; }
    }
}

namespace NonoRivals.BL.Models.Tournaments
{
    public class Leaderboard
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public Guid TournamentId { get; set; }
        public int Score { get; set; }
    }
}

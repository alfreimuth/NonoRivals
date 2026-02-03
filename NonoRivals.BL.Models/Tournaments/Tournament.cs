namespace NonoRivals.BL.Models.Tournaments
{
    public class Tournament
    {
        public Guid Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public List<Division> Divisions { get; set; } = new();
        public List<TournamentRegistration> Registrations { get; set; } = new();
    }
}

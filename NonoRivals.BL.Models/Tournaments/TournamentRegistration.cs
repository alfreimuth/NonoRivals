public class TournamentRegistration
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public Guid TournamentId { get; set; }
    public Guid DivisionId { get; set; }
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Active;
}

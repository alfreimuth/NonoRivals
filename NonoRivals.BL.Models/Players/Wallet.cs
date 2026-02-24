namespace NonoRivals.BL.Models.Players
{
    public class Wallet
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public double Balance { get; set; } = 0;
        public double PendingEarnings { get; set; } = 0;
        public double LifetimeEarnings { get; set; } = 0;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}

namespace NonoRivals.BL.Models.Players
{
    public class Subscription
    {
        public Guid Id { get; set; }

        public Guid PlayerId { get; set; }
        public Guid SubscriptionStatusId { get; set; }
        public SubscriptionStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool AutoRenew { get; set; }
        public DateTime? HoldUntil { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}

namespace NonoRivals.PL.Entities
{
    public partial class tblFakePaymentProfile : IEntity
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public string CardholderName { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string ExpirationMonth { get; set; } = string.Empty;
        public string ExpirationYear { get; set; } = string.Empty;
        public string Cvv { get; set; } = string.Empty;
        public string BillingZip { get; set; } = string.Empty;
        public DateTime UpdatedOn { get; set; } = DateTime.UtcNow;
        public virtual tblPlayer Player { get; set; } = null!;
    }
}

namespace NonoRivals.UI.Services
{
    public class AuthenticateRequestDto
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class AuthenticateResponseDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = "";
        public string Token { get; set; } = "";
    }

    public class FakePaymentProfileDto
    {
        public string CardholderName { get; set; } = "";
        public string CardNumber { get; set; } = "";
        public string ExpirationMonth { get; set; } = "";
        public string ExpirationYear { get; set; } = "";
        public string Cvv { get; set; } = "";
        public string BillingZip { get; set; } = "";
        public string MaskedCardNumber { get; set; } = "";
    }

    public class RegisterPlayerRequestDto
    {
        public NonoRivals.BL.Models.Players.Player Player { get; set; } = new();
        public int League { get; set; }
        public FakePaymentProfileDto PaymentProfile { get; set; } = new();
    }

    public class SubscriptionSummaryDto
    {
        public Guid PlayerId { get; set; }
        public string StatusLabel { get; set; } = "";
        public string StatusMessage { get; set; } = "";
        public string CurrentLeagueName { get; set; } = "";
        public string CurrentPlanName { get; set; } = "";
        public string CurrentPriceLabel { get; set; } = "";
        public string CurrentWeeklyTopPrize { get; set; } = "";
        public int CurrentLeague { get; set; }
        public int? PendingLeague { get; set; }
        public string? PendingLeagueName { get; set; }
        public DateTime? PendingLeagueEffectiveDateUtc { get; set; }
        public DateTime? NextBillingDateUtc { get; set; }
        public FakePaymentProfileDto PaymentProfile { get; set; } = new();
    }

    public class ChangeSubscriptionTierRequestDto
    {
        public int League { get; set; }
        public FakePaymentProfileDto PaymentProfile { get; set; } = new();
    }

    public class ApiMessageDto
    {
        public string Message { get; set; } = "";
    }
}

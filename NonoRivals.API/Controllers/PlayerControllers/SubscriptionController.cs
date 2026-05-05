using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NonoRivals.BL;
using NonoRivals.BL.Models.Players;
using NonoRivals.BL.Models.Tournaments;
using NonoRivals.PL.Data;
using NonoRivals.PL.Entities;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionController : GenericController<Subscription, SubscriptionManager, NonoRivalsEntities>
    {
        private readonly DbContextOptions<NonoRivalsEntities> _options;

        public SubscriptionController(ILogger<SubscriptionController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
            _options = options;
        }

        [HttpGet("player/{playerId:guid}")]
        public async Task<ActionResult<SubscriptionSummaryDto>> GetForPlayer(Guid playerId)
        {
            using var context = new NonoRivalsEntities(_options);

            var player = await context.tblPlayers
                .FirstOrDefaultAsync(p => p.Id == playerId);

            if (player == null)
                return NotFound();

            return Ok(await BuildSummaryAsync(context, player));
        }

        [HttpPost("player/{playerId:guid}/change-tier")]
        public async Task<ActionResult<SubscriptionSummaryDto>> ChangeTier(Guid playerId, ChangeSubscriptionTierRequest request)
        {
            if (!LeagueCatalog.IsValid(request.League))
                return BadRequest("League must be between 0 and 3.");

            using var context = new NonoRivalsEntities(_options);

            var player = await context.tblPlayers
                .FirstOrDefaultAsync(p => p.Id == playerId);

            if (player == null)
                return NotFound();

            var subscription = await context.tblSubscriptions
                .Include(s => s.Status)
                .FirstOrDefaultAsync(s => s.PlayerId == playerId);

            if (subscription == null)
                return BadRequest("Subscription not found.");

            var paymentProfile = await context.tblFakePaymentProfiles
                .FirstOrDefaultAsync(p => p.PlayerId == playerId);

            if (paymentProfile == null)
            {
                paymentProfile = new tblFakePaymentProfile
                {
                    Id = Guid.NewGuid(),
                    PlayerId = playerId
                };

                context.tblFakePaymentProfiles.Add(paymentProfile);
            }

            paymentProfile.CardholderName = request.PaymentProfile.CardholderName?.Trim() ?? string.Empty;
            paymentProfile.CardNumber = request.PaymentProfile.CardNumber?.Trim() ?? string.Empty;
            paymentProfile.ExpirationMonth = request.PaymentProfile.ExpirationMonth?.Trim() ?? string.Empty;
            paymentProfile.ExpirationYear = request.PaymentProfile.ExpirationYear?.Trim() ?? string.Empty;
            paymentProfile.Cvv = request.PaymentProfile.Cvv?.Trim() ?? string.Empty;
            paymentProfile.BillingZip = request.PaymentProfile.BillingZip?.Trim() ?? string.Empty;
            paymentProfile.UpdatedOn = DateTime.UtcNow;

            var currentTournament = player.TournamentId == null
                ? null
                : await context.tblTournaments.FirstOrDefaultAsync(t => t.Id == player.TournamentId.Value);

            var effectiveDate = currentTournament?.EndDate ?? TournamentSchedule.GetNextCycleStartUtc(DateTime.UtcNow);

            if (request.League == player.League)
            {
                if (player.PendingLeague.HasValue)
                {
                    player.PendingLeague = null;
                    player.PendingLeagueEffectiveDateUtc = null;
                }
            }
            else if (player.PendingLeague != request.League)
            {
                player.PendingLeague = request.League;
                player.PendingLeagueEffectiveDateUtc = effectiveDate;
            }

            if (subscription.Status?.Description == SubscriptionStatus.HoldingForTournament.ToString())
                subscription.HoldUntil = effectiveDate;

            await context.SaveChangesAsync();

            return Ok(await BuildSummaryAsync(context, player));
        }

        private static async Task<SubscriptionSummaryDto> BuildSummaryAsync(NonoRivalsEntities context, tblPlayer player)
        {
            var subscription = await context.tblSubscriptions
                .Include(s => s.Status)
                .FirstOrDefaultAsync(s => s.PlayerId == player.Id);

            var paymentProfile = await context.tblFakePaymentProfiles
                .FirstOrDefaultAsync(p => p.PlayerId == player.Id);

            var tournament = player.TournamentId == null
                ? null
                : await context.tblTournaments.FirstOrDefaultAsync(t => t.Id == player.TournamentId.Value);

            var currentLeague = LeagueCatalog.Get(player.League);
            var pendingLeague = player.PendingLeague.HasValue && LeagueCatalog.IsValid(player.PendingLeague.Value)
                ? LeagueCatalog.Get(player.PendingLeague.Value)
                : null;

            var statusLabel = subscription?.Status?.Description ?? SubscriptionStatus.Active.ToString();
            var nextBillingDateUtc = player.PendingLeagueEffectiveDateUtc
                ?? subscription?.HoldUntil
                ?? tournament?.EndDate
                ?? subscription?.StartDate;

            var statusMessage = statusLabel == SubscriptionStatus.HoldingForTournament.ToString()
                ? "You are in a temporary tournament now. Your first charge and full league placement begin next tournament period."
                : "Your subscription is active and your account is eligible for weekly league rewards.";

            if (pendingLeague != null && pendingLeague.Id != player.League)
            {
                statusMessage = $"You are staying in {currentLeague.LeagueName} until the next tournament period. You will switch to {pendingLeague.LeagueName} then, and you will not be charged until that change takes effect.";
            }

            return new SubscriptionSummaryDto
            {
                PlayerId = player.Id,
                StatusLabel = statusLabel,
                StatusMessage = statusMessage,
                CurrentLeague = player.League,
                CurrentLeagueName = currentLeague.LeagueName,
                CurrentPlanName = currentLeague.PlanName,
                CurrentPriceLabel = currentLeague.PriceLabel,
                CurrentWeeklyTopPrize = currentLeague.TopPrizeLabel,
                PendingLeague = player.PendingLeague,
                PendingLeagueName = pendingLeague?.LeagueName,
                PendingLeagueEffectiveDateUtc = player.PendingLeagueEffectiveDateUtc,
                NextBillingDateUtc = nextBillingDateUtc,
                PaymentProfile = new FakePaymentProfileDto
                {
                    CardholderName = paymentProfile?.CardholderName ?? string.Empty,
                    CardNumber = paymentProfile?.CardNumber ?? string.Empty,
                    ExpirationMonth = paymentProfile?.ExpirationMonth ?? string.Empty,
                    ExpirationYear = paymentProfile?.ExpirationYear ?? string.Empty,
                    Cvv = paymentProfile?.Cvv ?? string.Empty,
                    BillingZip = paymentProfile?.BillingZip ?? string.Empty,
                    MaskedCardNumber = MaskCardNumber(paymentProfile?.CardNumber)
                }
            };
        }

        private static string MaskCardNumber(string? cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return "No card on file";

            var digits = new string(cardNumber.Where(char.IsDigit).ToArray());
            if (digits.Length <= 4)
                return digits;

            return $"**** **** **** {digits[^4..]}";
        }
    }

    public class SubscriptionSummaryDto
    {
        public Guid PlayerId { get; set; }
        public string StatusLabel { get; set; } = string.Empty;
        public string StatusMessage { get; set; } = string.Empty;
        public string CurrentLeagueName { get; set; } = string.Empty;
        public string CurrentPlanName { get; set; } = string.Empty;
        public string CurrentPriceLabel { get; set; } = string.Empty;
        public string CurrentWeeklyTopPrize { get; set; } = string.Empty;
        public int CurrentLeague { get; set; }
        public int? PendingLeague { get; set; }
        public string? PendingLeagueName { get; set; }
        public DateTime? PendingLeagueEffectiveDateUtc { get; set; }
        public DateTime? NextBillingDateUtc { get; set; }
        public FakePaymentProfileDto PaymentProfile { get; set; } = new();
    }

    public class ChangeSubscriptionTierRequest
    {
        public int League { get; set; }
        public FakePaymentProfileDto PaymentProfile { get; set; } = new();
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using NonoRivals.API.Helpers;
using NonoRivals.API.Models;
using NonoRivals.API.Services;
using NonoRivals.BL.Models.Players;
using NonoRivals.PL.Entities;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : GenericController<Player, PlayerManager, NonoRivalsEntities>
    {
        private readonly IUserService userService;
        private new readonly ILogger<PlayerController> logger;
        private new readonly DbContextOptions<NonoRivalsEntities> options;

        public PlayerController(
            IUserService userService,
            ILogger<PlayerController> logger,
            DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
            this.userService = userService;
            this.options = options;
            this.logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Insert(Player player)
        {
            try
            {
                if (!LeagueCatalog.IsValid(player.League))
                    player.League = LeagueCatalog.Bronze;

                PlayerManager manager = new PlayerManager(options, logger);
                Guid id = await manager.InsertAsync(player);
                return Ok(id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating player");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterPlayerRequest request)
        {
            try
            {
                if (!LeagueCatalog.IsValid(request.League))
                    return BadRequest("League must be between 0 and 3.");

                request.Player.League = request.League;

                PlayerManager manager = new PlayerManager(options, logger);
                Guid id = await manager.InsertAsync(request.Player);

                using var context = new NonoRivalsEntities(options);
                var paymentProfile = await context.tblFakePaymentProfiles
                    .FirstOrDefaultAsync(p => p.PlayerId == id);

                if (paymentProfile == null)
                {
                    paymentProfile = new tblFakePaymentProfile
                    {
                        Id = Guid.NewGuid(),
                        PlayerId = id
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

                await context.SaveChangesAsync();

                return Ok(id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error registering player");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("authenticate")]
        public IActionResult Authenticate(AuthenticateRequest model)
        {
            var response = userService.Authenticate(model);

            if (response == null)
            {
                logger.LogWarning("Authentication unsuccessful for {Username}", model.Username);
                return BadRequest(new { message = "Username or password is incorrect" });
            }

            logger.LogInformation("Authentication successful for {Username}", model.Username);
            return Ok(response);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var users = await userService.GetAll();
            return Ok(users);
        }

        [HttpGet("{playerId}/suspension-status")]
        public async Task<IActionResult> GetSuspensionStatus(Guid playerId)
        {
            using var context = new NonoRivalsEntities(options);

            var latestCheat = await context.tblTelemeteryEvents
                .Where(t => t.PlayerId == playerId && t.DidCheat)
                .OrderByDescending(t => t.EndTime)
                .FirstOrDefaultAsync();

            if (latestCheat == null)
            {
                return Ok(new SuspensionStatusDto
                {
                    IsSuspended = false,
                    RemainingSeconds = 0,
                    Reason = "cheating or other account problems"
                });
            }

            var suspensionEndsAtUtc = latestCheat.EndTime.ToUniversalTime().AddHours(48);
            var remaining = suspensionEndsAtUtc - DateTime.UtcNow;

            return Ok(new SuspensionStatusDto
            {
                IsSuspended = remaining > TimeSpan.Zero,
                SuspensionEndsAtUtc = suspensionEndsAtUtc,
                RemainingSeconds = remaining > TimeSpan.Zero ? (int)Math.Ceiling(remaining.TotalSeconds) : 0,
                Reason = "puzzle completion that was too fast for the selected difficulty"
            });
        }
    }

    public class SuspensionStatusDto
    {
        public bool IsSuspended { get; set; }
        public DateTime? SuspensionEndsAtUtc { get; set; }
        public int RemainingSeconds { get; set; }
        public string Reason { get; set; } = "cheating or other account problems";
    }

    public class RegisterPlayerRequest
    {
        public Player Player { get; set; } = new();
        public int League { get; set; }
        public FakePaymentProfileDto PaymentProfile { get; set; } = new();
    }

    public class FakePaymentProfileDto
    {
        public string CardholderName { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string ExpirationMonth { get; set; } = string.Empty;
        public string ExpirationYear { get; set; } = string.Empty;
        public string Cvv { get; set; } = string.Empty;
        public string BillingZip { get; set; } = string.Empty;
        public string MaskedCardNumber { get; set; } = string.Empty;
    }
}

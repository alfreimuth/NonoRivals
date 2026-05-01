using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using NonoRivals.API.Helpers;
using NonoRivals.API.Models;
using NonoRivals.API.Services;
using NonoRivals.BL.Models.Players;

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
}

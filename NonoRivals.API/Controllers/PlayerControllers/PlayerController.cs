using NonoRivals.API.Models;
using Microsoft.AspNetCore.Authorization;
using NonoRivals.API.Services;
using NonoRivals.API.Helpers;
using NonoRivals.BL.Models.Players;

namespace NonoRivals.API.Controllers
{ 

    [Route("api/[controller]")]
    [ApiController]
    //Test thing.
    public class PlayerController : GenericController<Player, PlayerManager, NonoRivalsEntities>
    {
       private IUserService _userService;
       private new readonly ILogger<PlayerController> logger;
       private new readonly DbContextOptions<NonoRivalsEntities> options;

        public PlayerController(IUserService userService,
                          ILogger<PlayerController> logger,
                          DbContextOptions<NonoRivalsEntities> options) : base(logger, options)
        {
            this._userService = userService;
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
            var response = _userService.Authenticate(model);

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
            var users = await _userService.GetAll();
            return Ok(users);
        }
    }
}
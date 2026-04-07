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



        [HttpPost("authenticate")]
        public IActionResult Authenticate(AuthenticateRequest model)
        {
            var response = _userService.Authenticate(model);

            if (response == null)
            {
                logger.LogWarning("Authentication unsuccessful for {PlayerId}", model.PlayerId);
                return BadRequest(new { message = "Username or password is incorrect" });
            }
            logger.LogWarning("Authentication successful for {PlayerId}", model.PlayerId);
            return Ok(response);
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var users = _userService.GetAll();
            return Ok(users);
        }
    }
}
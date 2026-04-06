namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaderboardController : GenericController<Leaderboard, LeaderboardManager, NonoRivalsEntities>
    {
        public LeaderboardController(ILogger<LeaderboardController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
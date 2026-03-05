namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : GenericController<Tournament, TournamentManager, NonoRivalsEntities>
    {
        public PlayerController(ILogger<TournamentController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
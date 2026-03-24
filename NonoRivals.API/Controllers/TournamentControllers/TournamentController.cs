namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentController : GenericController<Tournament, TournamentManager, NonoRivalsEntities>
    {
        public TournamentController(ILogger<TournamentController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
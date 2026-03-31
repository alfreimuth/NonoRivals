namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentStatusController : GenericController<TournamentStatus, TournamentStatusManager, NonoRivalsEntities>
    {
        public TournamentStatusController(ILogger<TournamentStatusController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrizeSplitController : GenericController<PrizeSplit, PrizeSplitManager, NonoRivalsEntities>
    {
        public PrizeSplitController(ILogger<PrizeSplitController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
using NonoRivals.BL.Models.Players;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionStatusController : GenericController<SubscriptionStatus, SubscriptionStatusManager, NonoRivalsEntities>
    {
        public SubscriptionStatusController(ILogger<SubscriptionStatusController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
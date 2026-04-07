using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NonoRivals.BL;
using NonoRivals.BL.Models.Players;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionController : GenericController<Subscription, SubscriptionManager, NonoRivalsEntities>
    {
        public SubscriptionController(ILogger<SubscriptionController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
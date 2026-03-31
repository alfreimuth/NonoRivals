using NonoRivals.BL.Models.Players;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletController : GenericController<Wallet, WalletManager, NonoRivalsEntities>
    {
        public WalletController(ILogger<WalletController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
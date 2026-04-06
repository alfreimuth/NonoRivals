using NonoRivals.BL.Models.Brackets;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZipBracketController : GenericController<ZipBracket, ZipBracketManager, NonoRivalsEntities>
    {
        public ZipBracketController(ILogger<ZipBracketController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
using NonoRivals.BL.Models.Brackets;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgeZipBracketController : GenericController<AgeZipBracket, AgeZipBracketManager, NonoRivalsEntities>
    {
        public AgeZipBracketController(ILogger<AgeZipBracketController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
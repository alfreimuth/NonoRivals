using NonoRivals.BL.Models.Brackets;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgeBracketController : GenericController<AgeBracket, AgeBracketManager, NonoRivalsEntities>
    {
        public AgeBracketController(ILogger<AgeBracketController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
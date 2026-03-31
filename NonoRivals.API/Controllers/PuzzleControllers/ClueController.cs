using NonoRivals.BL.Managers.PuzzleManagers;
using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClueController : GenericController<Clue, ClueManager, NonoRivalsEntities>
    {
        public ClueController(ILogger<ClueController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
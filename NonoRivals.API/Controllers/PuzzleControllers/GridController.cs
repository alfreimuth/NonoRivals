using NonoRivals.BL.Managers.PuzzleManagers;
using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GridController : GenericController<Grid, GridManager, NonoRivalsEntities>
    {
        public GridController(ILogger<GridController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Managers.PuzzleManagers;
using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.API.Controllers.PuzzleControllers
{
    public class PuzzleStorageController : GenericController<PuzzleStorage, PuzzleStorageManager, NonoRivalsEntities>
    {
        public PuzzleStorageController(ILogger<PuzzleStorageController> logger, DbContextOptions<NonoRivalsEntities> options)
            : base(logger, options)
        {

        }
    }
}

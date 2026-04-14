using Microsoft.AspNetCore.Mvc;

namespace NonoRivals.API.Controllers.PuzzleControllers
{
    public class PuzzleStorageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

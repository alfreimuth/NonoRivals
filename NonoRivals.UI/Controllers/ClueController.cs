using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.UI.Controllers
{
    public class ClueController : GenericController<Clue>
    {
        public ClueController(ApiClient httpClient, ILogger<GenericController<Clue>> logger) : base(httpClient, logger) { }
        public ClueController() : base() { }    
    }
}

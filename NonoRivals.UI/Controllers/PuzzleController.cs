using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.UI.Controllers
{
    public class PuzzleController : GenericController<Puzzle>
    {
        public PuzzleController(ApiClient httpClient,
                                    ILogger<GenericController<Puzzle>> logger) 
                                    : base(httpClient, logger) { }
        public  PuzzleController():base()
        {}
    }
}

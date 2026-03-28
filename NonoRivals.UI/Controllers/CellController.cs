using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Puzzles;

namespace NonoRivals.UI.Controllers
{
    public class CellController : GenericController<Cell>
    {
        public CellController(ApiClient httpClient ,ILogger<GenericController<Cell>> logger): base(httpClient,logger) { }

        public CellController(): base() { }
    }
}

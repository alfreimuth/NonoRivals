using Castle.Core.Resource;
using NonoRivals.BL.Models.Puzzles;
using Microsoft.AspNetCore.Mvc;

namespace NonoRivals.UI.Controllers
{
    public class GridController :GenericController<Grid>
    {
        public GridController(ApiClient httpClient,
                                   ILogger<GenericController<Grid>> logger)
                                   : base(httpClient, logger) { }
        public GridController() :base()
        { } 
    }
}

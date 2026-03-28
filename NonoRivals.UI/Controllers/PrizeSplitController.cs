using Castle.Core.Resource;
using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Tournaments;

namespace NonoRivals.UI.Controllers
{
    public class PrizeSplitController : GenericController<PrizeSplit>
    {
        public PrizeSplitController(ApiClient httpClient,
                                   ILogger<GenericController<PrizeSplit>> logger)
                                   : base(httpClient, logger) { }
        public PrizeSplitController() : base() { }
    }
}

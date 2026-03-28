using Castle.Core.Resource;
using Microsoft.AspNetCore.Mvc;

namespace NonoRivals.UI.Controllers
{
    public class TournamentStatusController : GenericController<TournamentStatus>
    {
        public TournamentStatusController(ApiClient httpClient,
                                   ILogger<GenericController<TournamentStatus>> logger)
                                   : base(httpClient, logger) { }
        public TournamentStatusController() :base() { }
    }
}

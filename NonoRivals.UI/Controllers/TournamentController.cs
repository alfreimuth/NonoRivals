using Castle.Core.Resource;
using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Tournaments;

namespace NonoRivals.UI.Controllers
{
    public class TournamentController : GenericController<Tournament>
    {
        public TournamentController(ApiClient httpClient,
                                   ILogger<GenericController<Tournament>> logger)
                                   : base(httpClient, logger) 
        { }
        public TournamentController() : base() { }
    }
}

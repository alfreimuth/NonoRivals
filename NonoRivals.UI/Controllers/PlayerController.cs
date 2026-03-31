using Castle.Core.Resource;
using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Players;

namespace NonoRivals.UI.Controllers
{
    public class PlayerController : GenericController<Player>
    {
        public PlayerController(ApiClient httpClient,
                                   ILogger<GenericController<Player>> logger)
                                   : base(httpClient, logger) { }
        public PlayerController() : base() { }
    }
}

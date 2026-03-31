using Castle.Core.Resource;
using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Players;

namespace NonoRivals.UI.Controllers
{
    public class WalletController : GenericController<Wallet>
    {
        public WalletController(ApiClient httpClient,
                                   ILogger<GenericController<Wallet>> logger)
                                   : base(httpClient, logger) { }
        public WalletController():base() { }
    }
}

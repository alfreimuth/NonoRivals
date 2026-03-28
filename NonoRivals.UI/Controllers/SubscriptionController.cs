using Castle.Core.Resource;
using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Players;

namespace NonoRivals.UI.Controllers
{
    public class SubscriptionController : GenericController<Subscription>
    {
        public SubscriptionController(ApiClient httpClient,
                                   ILogger<GenericController<Subscription>> logger)
                                   : base(httpClient, logger) { }
        public SubscriptionController() : base() { }
    }
}

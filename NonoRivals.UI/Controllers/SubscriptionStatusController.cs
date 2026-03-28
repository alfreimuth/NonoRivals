using Microsoft.AspNetCore.Mvc;
using NonoRivals.UI.Components.Player;


namespace NonoRivals.UI.Controllers
{
    public class SubscriptionStatusController : GenericController<SubscriptionStatus>
    {
        public SubscriptionStatusController(ApiClient httpClient, ILogger<GenericController<SubscriptionStatus>> logger): base(httpClient,logger) { }
        public SubscriptionStatusController() :base() { }
    }
}

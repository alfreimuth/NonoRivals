using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Tournaments;

namespace NonoRivals.UI.Controllers
{
    public class LeaderboardController : GenericController<Leaderboard>
    {
        public LeaderboardController(ApiClient httpClient, ILogger<GenericController<Leaderboard>> logger): base(httpClient,logger) 
        { }
        public LeaderboardController() : base() { }
    }
}

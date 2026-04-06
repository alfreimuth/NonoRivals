using NonoRivals.BL.Models.Players;
using NonoRivals.UI.Extensions;

namespace NonoRivals.UI.Models
{
    public static class Authenticate
    {
        public static bool IsAuthenticated(HttpContext context)
        {
            if (context.Session.GetObject<Player>("user") != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

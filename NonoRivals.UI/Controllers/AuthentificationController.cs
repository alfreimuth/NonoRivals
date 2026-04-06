using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Brackets;
using NonoRivals.UI.Models;

namespace NonoRivals.UI.Controllers
{
    public class AuthenticateController : Controller
    {
        public IActionResult AuthenticateUser()
        {
            if (!Authenticate.IsAuthenticated(HttpContext))
            {
                return RedirectToAction("Login",
                                        "User",
                                        new
                                        {
                                            returnUrl = (HttpContext?.Request == null ? "/"
                                        : UriHelper.GetDisplayUrl(HttpContext.Request))
                                        });

            }
            return null!;   // Is authenticated...continue on.
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Brackets;

namespace NonoRivals.UI.Controllers
{
    public class AgeZipBracketController : GenericController<AgeZipBracket>
    {
        public AgeZipBracketController(ApiClient httpClient,
                                    ILogger<GenericController<AgeZipBracket>> logger)
                                    : base(httpClient, logger) { }
        public AgeZipBracketController() : base()
        { }
    }
}

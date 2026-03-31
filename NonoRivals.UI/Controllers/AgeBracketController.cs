using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Brackets;

namespace NonoRivals.UI.Controllers
{
    public class AgeBracketController : GenericController<AgeBracket>
    {
        public AgeBracketController(ApiClient httpClient,
                                    ILogger<GenericController<AgeBracket>> logger) 
                                    : base(httpClient, logger) { }
        public AgeBracketController():base()
        {}
    }
}

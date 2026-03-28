using Castle.Core.Resource;
using Microsoft.AspNetCore.Mvc;
using NonoRivals.BL.Models.Brackets;

namespace NonoRivals.UI.Controllers
{
    public class ZipBracketController : GenericController<ZipBracket>
    {
       public ZipBracketController(ApiClient httpClient,
                                   ILogger<GenericController<ZipBracket>> logger)
                                   : base(httpClient, logger) { }
        public ZipBracketController():base() { }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace EnergyGO.Kowanet.Website.Controllers
{
    [ResponseCache(Duration = 86400)]
    public class PartnersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
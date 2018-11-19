using Microsoft.AspNetCore.Mvc;

namespace EnergyGO.Kowanet.Website.Controllers
{
    [ResponseCache(Duration = 86400)]
    public class HomeController : Controller
    {
        [HttpGet]
        [ResponseCache(Duration = 86400)]
        public IActionResult Index()
        {
            return View();
        }
    }
}

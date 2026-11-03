using Microsoft.AspNetCore.Mvc;

namespace EnergyGO.Kowanet.Website.Controllers
{
    public class InformationController : Controller
    {
        [HttpGet]
        [ResponseCache(Duration = 86400)]
        public IActionResult NaturalGasFree()
        {
            return View();
        }

        [HttpGet]
        [ResponseCache(Duration = 86400)]
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace EnergyGO.Kowanet.Website.Controllers
{
    [ResponseCache(Duration = 86400)]
    public class ResultsController : Controller
    {
        [HttpGet]
        [ResponseCache(Duration = 86400)]
        public IActionResult Index()
        {
            return View();
        }
    }
}
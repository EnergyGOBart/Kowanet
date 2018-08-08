using Microsoft.AspNetCore.Mvc;

namespace EnergyGO.Kowanet.Website.Controllers
{
    [ResponseCache(Duration = 86400)]
    public class ResultsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
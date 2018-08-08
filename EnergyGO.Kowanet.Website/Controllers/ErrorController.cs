using EnergyGO.Kowanet.Website.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;

namespace EnergyGO.Kowanet.Website.Controllers
{
    public class ErrorController : Controller
    {
        [ResponseCache(Duration = 86400)]
        public IActionResult Unknown()
        {
            HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Route("/Error/{code}")]
        public IActionResult StatusCodeErrors(string code)
        {
            switch (code)
            {
                case "404":
                    HttpContext.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    return View("Error404");
            }

            return RedirectToAction(nameof(Unknown));
        }
    }
}
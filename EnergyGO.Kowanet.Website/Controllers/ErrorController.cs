using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using EnergyGO.Kowanet.Website.Models;
using Microsoft.AspNetCore.Mvc;

namespace EnergyGO.Kowanet.Website.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Unknown()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Route("/CustomErrorPages/{code}")]
        public IActionResult StatusCodeErrors(string code)
        {
            ViewData["statusCode"] = code;
            return View();
        }
    }
}
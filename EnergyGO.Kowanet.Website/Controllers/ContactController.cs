using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnergyGO.Kowanet.Website.Models;
using Microsoft.AspNetCore.Mvc;

namespace EnergyGO.Kowanet.Website.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Send email

                ViewBag.Status = "Success";
                ViewBag.Message = "Uw bericht is verzonden.";
            }
            catch (Exception )
            {
                // Logging required
                ViewBag.Status = "Mislukt";
                ViewBag.Message = "Er is een fout opgetreden, uw bericht is niet verzonden.";
            }

            return View("SendResult", model);
        }
    }
}
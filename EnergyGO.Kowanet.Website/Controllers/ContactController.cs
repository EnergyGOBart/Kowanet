using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnergyGO.Kowanet.Website.Models;
using EnergyGO.Kowanet.Website.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnergyGO.Kowanet.Website.Controllers
{
    public class ContactController : Controller
    {
        private IEmailSender emailSender;

        public ContactController(IEmailSender emailSender)
        {
            this.emailSender = emailSender;
        }
        
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await emailSender.SendEmailAsync(model.Email, model.Subject, model.Message);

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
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

        [ResponseCache(Duration = 86400)]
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

                ViewBag.Status = Resources.Translations.ContactFormSuccessStatus;
                ViewBag.Message = Resources.Translations.ContactFormSuccessMessage;
            }
            catch (Exception )
            {
                // Logging required
                ViewBag.Status = Resources.Translations.ContactFormFailedStatus;
                ViewBag.Message = Resources.Translations.ContactFormFailedMessage;
            }

            return View("SendResult", model);
        }
    }
}
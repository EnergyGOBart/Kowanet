using EnergyGO.Kowanet.Website.Models;
using EnergyGO.Kowanet.Website.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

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
                // Spam check
                if (String.IsNullOrEmpty(model.Email))
                {
                    await emailSender.SendEmailAsync(model.RealEmail, model.Subject, model.Message);
                }
                                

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
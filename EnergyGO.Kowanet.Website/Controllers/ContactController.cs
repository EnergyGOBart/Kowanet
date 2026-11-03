using EnergyGO.Kowanet.Website.Models;
using EnergyGO.Kowanet.Website.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace EnergyGO.Kowanet.Website.Controllers
{
    public partial class ContactController : Controller
    {
        public const string RateLimitPolicy = "contact";

        private IEmailSender emailSender;
        private ILogger<ContactController> logger;

        public ContactController(IEmailSender emailSender, ILogger<ContactController> logger)
        {
            this.emailSender = emailSender;
            this.logger = logger;
        }

        // Not cached: the form contains a per-user antiforgery token.
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting(RateLimitPolicy)]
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
            catch (Exception ex)
            {
                LogSendFailed(logger, ex);
                ViewBag.Status = Resources.Translations.ContactFormFailedStatus;
                ViewBag.Message = Resources.Translations.ContactFormFailedMessage;
            }

            return View("SendResult", model);
        }

        [LoggerMessage(Level = LogLevel.Error, Message = "Failed to send contact form email")]
        private static partial void LogSendFailed(ILogger logger, Exception exception);
    }
}
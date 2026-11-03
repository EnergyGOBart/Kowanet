using EnergyGO.Kowanet.Website.Common;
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

        [HttpGet]
        [ResponseCache(Duration = 86400)]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [RequireSameOrigin]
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
                    LogSent(logger);
                }
                else
                {
                    LogSpamCaught(logger);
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

        // Never log the email address, subject or message: these are personal data.
        [LoggerMessage(Level = LogLevel.Information, Message = "Contact form email sent")]
        private static partial void LogSent(ILogger logger);

        [LoggerMessage(Level = LogLevel.Information, Message = "Contact form submission caught by the spam filter")]
        private static partial void LogSpamCaught(ILogger logger);

        [LoggerMessage(Level = LogLevel.Error, Message = "Failed to send contact form email")]
        private static partial void LogSendFailed(ILogger logger, Exception exception);
    }
}
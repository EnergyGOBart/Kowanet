using EnergyGO.Kowanet.Website.Models.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace EnergyGO.Kowanet.Website.Services
{
    // This class is used by the application to send email for account confirmation and password reset.
    // For more details see https://go.microsoft.com/fwlink/?LinkID=532713
    // TODO: create library
    //
    // Dependency injection: services.AddSingleton<IEmailSender, EmailSender>(); in ConfigureServices in startup
    public class EmailSender : IEmailSender
    {
        // SmtpClient doesn't report its calls, so they are traced here and show up as
        // dependencies in Application Insights (registered in Startup).
        public const string ActivitySourceName = "EnergyGO.Kowanet.Website.Email";
        private static readonly ActivitySource activitySource = new ActivitySource(ActivitySourceName);

        private SparkPostOptions mailOptions;

        public EmailSender(IOptions<SparkPostOptions> options)
        {
            mailOptions = options.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            using var mail = new MailMessage()
            {
                From = new MailAddress("no-reply@energygo.nl"),
                Subject = "[KoWaNet] " + subject,
                Body = string.Format(CultureInfo.InvariantCulture, "{0}\n\ncontact: {1}", message, email),
            };

            mail.To.Add(mailOptions.Recipient);
            mail.ReplyToList.Add(new MailAddress(email));

            // SmtpClient is not thread-safe, so use a new instance for every message.
            using var smtp = new SmtpClient(mailOptions.Server)
            {
                EnableSsl = true,
                Port = mailOptions.Port,
                Credentials = new System.Net.NetworkCredential(mailOptions.User, mailOptions.Key)
            };

            using var activity = activitySource.StartActivity("SMTP send", ActivityKind.Client);
            activity?.SetTag("server.address", mailOptions.Server);
            activity?.SetTag("server.port", mailOptions.Port);

            try
            {
                await smtp.SendMailAsync(mail);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                activity?.AddException(ex);
                throw;
            }
        }
    }
}

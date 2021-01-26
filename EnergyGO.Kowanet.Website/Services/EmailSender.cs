using EnergyGO.Kowanet.Website.Models.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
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
        private SmtpClient smtp = null;
        private SparkPostOptions mailOptions;

        public EmailSender(IOptions<SparkPostOptions> options)
        {
            mailOptions = options.Value;

            smtp = new SmtpClient(mailOptions.Server)
            {
                EnableSsl = true,
                Port = mailOptions.Port,
                Credentials = new System.Net.NetworkCredential(mailOptions.User, mailOptions.Key)
            };
        }

        public Task SendEmailAsync(string email, string subject, string message)
        {
            var mail = new MailMessage()
            {
                From = new MailAddress("no-reply@energygo.nl"),
                Subject = "[KoWaNet] " + subject,
                Body = string.Format("{0}\n\ncontact: {1}", message, email),
            };

            mail.To.Add(mailOptions.Recipient);
            mail.ReplyToList.Add(new MailAddress(email));
            
            smtp.SendAsync(mail, null);
            return Task.CompletedTask;
        }
    }
}

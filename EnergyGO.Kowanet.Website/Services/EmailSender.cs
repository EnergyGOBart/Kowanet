using EnergyGO.Kowanet.Website.Models.Options;
using Lettermint;
using Lettermint.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace EnergyGO.Kowanet.Website.Services
{
    /// <summary>
    ///    Sends email through Lettermint.
    /// </summary>
    /// <remarks>
    ///    A missing or invalid token does not prevent the application from starting. Instead,
    ///    <see cref="IsConfigured"/> is <see langword="false"/> and every send fails.
    /// </remarks>
    public sealed partial class EmailSender : IEmailSender, IDisposable
    {
        private const string SenderAddress = "KoWaNet <DoNotReply@energygo.nl>";

        private EmailOptions mailOptions;
        private ILogger<EmailSender> logger;

        // The client is thread-safe and reuses its connections, so one instance is shared.
        private LettermintClient client;

        public EmailSender(IOptions<EmailOptions> options, ILogger<EmailSender> logger)
        {
            mailOptions = options.Value;
            this.logger = logger;
            client = CreateClient(mailOptions.ProjectToken);
        }

        public bool IsConfigured => client != null;

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            if (client == null)
            {
                throw new InvalidOperationException("Lettermint:ProjectToken is missing or invalid.");
            }

            var mail = new SendMailRequest
            {
                From = SenderAddress,
                To = [mailOptions.Recipient],
                ReplyTo = [email],
                Subject = "[KoWaNet] " + subject,
                Text = string.Format(CultureInfo.InvariantCulture, "{0}\n\ncontact: {1}", message, email),
            };

            try
            {
                var response = await client.Emails.SendAsync(mail);
                LogSendAccepted(logger, response.MessageId, response.Status);
            }
            catch (LettermintApiException exception)
            {
                // Only the status and error code are logged, the message contains personal data.
                LogSendRejected(logger, (int)exception.StatusCode, exception.Code);
                throw;
            }
        }

        public void Dispose() => client?.Dispose();

        private static LettermintClient CreateClient(string sendingToken)
        {
            // A team token cannot send email.
            if (string.IsNullOrWhiteSpace(sendingToken) || sendingToken.StartsWith("lm_team_", StringComparison.Ordinal))
            {
                return null;
            }

            // This constructor checks the format of the token (lm_...), so a placeholder is rejected.
            try
            {
                return new LettermintClient(sendingToken);
            }
            catch (LettermintConfigException)
            {
                return null;
            }
        }

        [LoggerMessage(Level = LogLevel.Information, Message = "Email {MessageId} was accepted by Lettermint, status: {Status}")]
        private static partial void LogSendAccepted(ILogger logger, string messageId, MessageStatus status);

        [LoggerMessage(Level = LogLevel.Warning, Message = "Email was rejected by Lettermint, HTTP {StatusCode}, code: {Code}")]
        private static partial void LogSendRejected(ILogger logger, int statusCode, string code);
    }
}

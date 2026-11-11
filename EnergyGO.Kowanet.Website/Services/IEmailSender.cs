using System.Threading.Tasks;

namespace EnergyGO.Kowanet.Website.Services
{
    public interface IEmailSender
    {
        /// <summary>
        ///    Gets a value indicating whether a valid sending token is configured.
        /// </summary>
        bool IsConfigured { get; }

        Task SendEmailAsync(string email, string subject, string message);
    }
}

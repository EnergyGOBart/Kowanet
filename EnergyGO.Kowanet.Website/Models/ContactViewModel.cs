using System.ComponentModel.DataAnnotations;

namespace EnergyGO.Kowanet.Website.Models
{
    public class ContactViewModel
    {
        /* We'll try to trick spam bots by using the email 
         * input instead of realemail input
         */

        /// <summary>
        ///    The email adres of the user.
        /// </summary>
        [Display(Name = "EmailDisplayName")]
        [StringLength(256, ErrorMessage = "EmailStringLengthError")]
        [EmailAddress(ErrorMessage = "EmailInvalidError")]
        [Required(ErrorMessage = "EmailRequiredError")]
        public string RealEmail { get; set; }

        [Display(Name = "SubjectDisplayName")]
        [StringLength(256, ErrorMessage = "SubjectStringLengthError")]
        public string Subject { get; set; }

        [Display(Name = "MessageDisplayName")]
        [Required(ErrorMessage = "MessageRequiredError")]
        [StringLength(10000, ErrorMessage = "MessageStringLengthError")]
        public string Message { get; set; }

        /// <summary>
        ///   Leave this field empty. Used to trick spambots. For the email address
        ///   use <see cref="RealEmail"/>.
        /// </summary>
        [Display(Name = "AntiSpamDisplayName")]
        public string Email { get; set; }
    }
}

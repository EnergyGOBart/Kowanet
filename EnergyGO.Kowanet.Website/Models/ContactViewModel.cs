using System.ComponentModel.DataAnnotations;

namespace EnergyGO.Kowanet.Website.Models
{
    public class ContactViewModel
    {
        [Display(Name = "EmailDisplayName")]
        [StringLength(256, ErrorMessage = "EmailStringLengthError")]
        [EmailAddress(ErrorMessage = "EmailInvalidError")]
        [Required(ErrorMessage = "EmailRequiredError")]
        public string Email { get; set; }

        [Display(Name = "SubjectDisplayName")]
        [StringLength(256, ErrorMessage = "SubjectStringLengthError")]
        public string Subject { get; set; }

        [Display(Name = "MessageDisplayName")]
        [Required(ErrorMessage = "MessageRequiredError")]
        [StringLength(10000, ErrorMessage = "MessageStringLengthError")]
        public string Message { get; set; }

        [Display(Name = "AntiSpamDisplayName")]
        public string MapsItna { get; set; }
    }
}

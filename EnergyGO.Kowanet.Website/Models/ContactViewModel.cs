using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace EnergyGO.Kowanet.Website.Models
{
    public class ContactViewModel
    {
        [Display(Name = "Uw naam:")]
        [StringLength(256)]
        [Required(ErrorMessage = "Dit veld is verplicht.")]
        public string Name { get; set; }

        [Display(Name = "Uw email adres:")]
        [StringLength(256)]
        [EmailAddress(ErrorMessage = "Ongeldig email adres")]
        [Required(ErrorMessage = "Dit veld is verplicht.")]
        public string Email { get; set; }

        [Display(Name = "Onderwerp:")]
        [StringLength(256)]
        [Required(ErrorMessage = "Dit veld is verplicht.")]
        public string Subject { get; set; }

        [Display(Name = "Bericht:")]
        [Required(ErrorMessage = "Dit veld is verplicht.")]
        public string Message { get; set; }
    }
}

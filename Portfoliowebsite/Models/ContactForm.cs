using System.ComponentModel.DataAnnotations;

namespace Portfoliowebsite.Models
{
    public class ContactForm
    {
        [Required(ErrorMessage = "Naam is verplicht")]
        [MinLength(2, ErrorMessage = "Naam moet minimaal 2 tekens bevatten")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is verplicht")]
        [EmailAddress(ErrorMessage = "Ongeldig email adres")]
        public string Email { get; set; }

        public string Subject { get; set; }

        [Required(ErrorMessage = "Bericht is verplicht")]
        [MinLength(5, ErrorMessage = "Bericht moet minimaal 5 tekens bevatten")]
        public string Message { get; set; }

        public string? Website { get; set; } // honeypot
    }
}

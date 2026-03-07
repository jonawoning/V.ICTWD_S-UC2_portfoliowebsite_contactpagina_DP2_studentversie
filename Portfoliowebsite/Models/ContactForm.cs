using System.ComponentModel.DataAnnotations;

namespace Portfoliowebsite.Models
{
    public class ContactForm
    {
        [Required]
        [MinLength(2)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Subject { get; set; }

        [Required]
        [MinLength(5)]
        public string Message { get; set; }

        public string Website { get; set; } // honeypot
    }
}

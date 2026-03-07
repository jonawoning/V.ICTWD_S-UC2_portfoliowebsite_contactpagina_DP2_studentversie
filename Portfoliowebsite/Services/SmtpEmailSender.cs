using System.Net;
using System.Net.Mail;

namespace Portfoliowebsite.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        public async Task SendAsync(string Name, string Email, string Subject, string Message)
        {
            var smtp = new SmtpClient("sandbox.smtp.mailtrap.io", 2525)
            {
                EnableSsl = false,
                Credentials = new NetworkCredential("41e6b34558bb1c", "b9a020da9bd6b0") // TODO: vervang met je eigen mailtrap credentials
            };

            var mail = new MailMessage();
            mail.From = new MailAddress("contact@optistyle.nl", "OptiStyle");

            mail.To.Add("jonawoningyt@gmail.com");

            mail.Subject = $"Contact: {Subject}";
            mail.Body = $"Naam: {Name}\nEmail: {Email}\nBericht:\n{Message}";

            await smtp.SendMailAsync(mail);
        }
    }
}

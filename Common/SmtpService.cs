using System.Net;
using System.Net.Mail;

namespace SocialMedia.Common
{
    public class SmtpService
    {
        private readonly string _email;
        private readonly string _password;

        public SmtpService(IConfiguration config)
        {
            _email = config["Smtp:Email"]!;
            _password = config["Smtp:Password"]!;
        }

        public async Task SendEmailAsync(string subject, string body, string email)
        {
            using var mail = new MailMessage();
            mail.From = new MailAddress(_email, "Social media");
            mail.Subject = subject;
            mail.To.Add(email);
            mail.Body = body;

            using var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential(_email, _password),
            };

            await smtpClient.SendMailAsync(mail);
        }
    }
}

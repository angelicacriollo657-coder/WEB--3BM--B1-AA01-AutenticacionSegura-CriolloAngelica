using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Autenticacion3capasBM.Data
{
    public class EmailSender:IEmailSender
    {
        private readonly IConfiguration _config;

        public EmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var server = _config["EmailSettings:SmtpServer"]!;
            var port = int.Parse(_config["EmailSettings:Port"]!);
            var sender = _config["EmailSettings:SenderEmail"]!;
            var password = _config["EmailSettings:AppPassword"]!;

            using var client = new SmtpClient(server, port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(sender, password)
            };

            var mail = new MailMessage(sender, email, subject, htmlMessage)
            {
                IsBodyHtml = true
            };

            await client.SendMailAsync(mail);
        }
    }
}

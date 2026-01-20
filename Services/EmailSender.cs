using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EMS.Services
{
    public class EmailSettings
    {
        internal readonly string From;

        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string SenderName { get; set; }
        public string SenderEmail { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public interface IEmailSender
    {
        Task SendEmailAsync(string toEmail, string subject, string templatePath, Dictionary<string, string> placeholders);
    }

    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _settings;

        public EmailSender(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        // ✅ Reuse your template method
        public static async Task<string> GetEmailTemplateAsync(string templatePath, Dictionary<string, string> placeholders)
        {
            var template = await File.ReadAllTextAsync(templatePath);

            foreach (var placeholder in placeholders)
            {
                template = template.Replace(placeholder.Key, placeholder.Value);
            }

            return template;
        }

        // ✅ Actual email sending
        public async Task SendEmailAsync(string toEmail, string subject, string templatePath, Dictionary<string, string> placeholders)
        {
            string body = await GetEmailTemplateAsync(templatePath, placeholders);

            using var client = new SmtpClient(_settings.SmtpServer, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }
    }
}

using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<EmailService> logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            this.configuration = configuration;
            this.logger = logger;
        }

        public async Task SendAsync(string to, string subject, string htmlBody)
        {
            var from = GetRequired("Email:From");
            var host = GetRequired("Email:Host");
            var port = int.Parse(GetRequired("Email:Port"));
            var username = GetRequired("Email:Username");
            var password = GetRequired("Email:Password");

            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(from));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlBody };

            using var smtp = new SmtpClient();

            smtp.CheckCertificateRevocation = false;

            logger.LogDebug("Connecting to SMTP server {Host}:{Port}", host, port);

            await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(username, password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            // Recipient and body are intentionally not logged (personal data, reset links)
            logger.LogInformation("Email with subject {Subject} sent", subject);
        }

        private string GetRequired(string key)
        {
            var value = configuration[key];

            if (string.IsNullOrWhiteSpace(value))
            {
                logger.LogError("Email configuration value {ConfigKey} is missing", key);
                throw new InvalidOperationException($"Email configuration '{key}' is not set.");
            }

            return value;
        }
    }
}
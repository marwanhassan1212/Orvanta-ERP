
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Orvanta.Services.Interfaces;
using Orvanta.Settings;

namespace Orvanta.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(
            string to,
            string subject,
            string htmlBody)
        {
            var missingSettings = new List<string>();

            if (string.IsNullOrWhiteSpace(_settings.SmtpServer))
                missingSettings.Add(nameof(_settings.SmtpServer));

            if (_settings.Port <= 0)
                missingSettings.Add(nameof(_settings.Port));

            if (string.IsNullOrWhiteSpace(_settings.Username))
                missingSettings.Add(nameof(_settings.Username));

            if (string.IsNullOrWhiteSpace(_settings.Password))
                missingSettings.Add(nameof(_settings.Password));

            if (string.IsNullOrWhiteSpace(_settings.SenderEmail))
                missingSettings.Add(nameof(_settings.SenderEmail));

            if (missingSettings.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Missing EmailSettings: {string.Join(", ", missingSettings)}");
            }

            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    _settings.SenderName,
                    _settings.SenderEmail));

            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            message.Body = new BodyBuilder
            {
                HtmlBody = htmlBody
            }.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();

            await client.ConnectAsync(
                _settings.SmtpServer.Trim(),
                _settings.Port,
                SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(
                _settings.Username.Trim(),
                _settings.Password.Trim());

            await client.SendAsync(message);

            await client.DisconnectAsync(true);
        }
    }
}

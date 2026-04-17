using ASC.Web.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ASC.Web.Services
{
    public class AuthMessageSender : IEmailSender, ISmsSender, Microsoft.AspNetCore.Identity.UI.Services.IEmailSender
    {
        private readonly ApplicationSettings _settings;
        private readonly ILogger<AuthMessageSender> _logger;

        public AuthMessageSender(IOptions<ApplicationSettings> settings, ILogger<AuthMessageSender> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(_settings.SMTPServer) || string.IsNullOrWhiteSpace(_settings.SMTPAccount))
            {
                _logger.LogWarning("SMTP settings are not configured. Email to {Email} was not sent.", email);
                return;
            }

            var mail = new MimeMessage();
            mail.From.Add(MailboxAddress.Parse(_settings.SMTPAccount));
            mail.To.Add(MailboxAddress.Parse(email));
            mail.Subject = subject;
            mail.Body = new BodyBuilder { HtmlBody = message }.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_settings.SMTPServer, _settings.SMTPPort, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_settings.SMTPAccount, _settings.SMTPPassword);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }

        public Task SendSmsAsync(string number, string message)
        {
            _logger.LogInformation("SMS sender not configured. Message to {Phone} ignored.", number);
            return Task.CompletedTask;
        }

        Task Microsoft.AspNetCore.Identity.UI.Services.IEmailSender.SendEmailAsync(string email, string subject, string htmlMessage)
        {
            return SendEmailAsync(email, subject, htmlMessage);
        }
    }
}

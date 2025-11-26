using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;

namespace BusinessApp.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly string _smtpUser;
        private readonly string _smtpPass;
        private readonly string _host;
        private readonly int _port;
        private readonly bool _enableSsl;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(string smtpUser, string smtpPass, string host = "smtp.gmail.com", int port = 587, bool enableSsl = true, ILogger<SmtpEmailSender>? logger = null)
        {
            _smtpUser = smtpUser ?? throw new ArgumentNullException(nameof(smtpUser));
            _smtpPass = smtpPass ?? throw new ArgumentNullException(nameof(smtpPass));
            _host = host;
            _port = port;
            _enableSsl = enableSsl;
            _logger = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<SmtpEmailSender>.Instance;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // SmtpClient is simple and works for typical scenarios; ensure network access and correct credentials.
            try
            {
                using var msg = new MailMessage();
                msg.From = new MailAddress(_smtpUser);
                msg.To.Add(new MailAddress(email));
                msg.Subject = subject;
                msg.Body = htmlMessage;
                msg.IsBodyHtml = true;

                using var client = new SmtpClient(_host, _port)
                {
                    Credentials = new NetworkCredential(_smtpUser, _smtpPass),
                    EnableSsl = _enableSsl,
                };

                // Use SendMailAsync to avoid blocking
                return client.SendMailAsync(msg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed sending email to {Email}", email);
                // Don't throw to avoid breaking user flow — Identity expects SendEmailAsync to complete.
                return Task.CompletedTask;
            }
        }
    }
}
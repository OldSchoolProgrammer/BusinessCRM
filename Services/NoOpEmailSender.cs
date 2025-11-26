using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;

namespace BusinessApp.Services
{
    /// <summary>
    /// No-op email sender used when SMTP credentials are not configured.
    /// Logs the email so developers can inspect it without sending.
    /// </summary>
    public class NoOpEmailSender : IEmailSender
    {
        private readonly ILogger<NoOpEmailSender> _logger;

        public NoOpEmailSender(ILogger<NoOpEmailSender>? logger = null)
        {
            _logger = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<NoOpEmailSender>.Instance;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            _logger.LogInformation("NoOpEmailSender: To={Email} Subject={Subject} BodyLength={Length}", email, subject, htmlMessage?.Length ?? 0);
            return Task.CompletedTask;
        }
    }
}
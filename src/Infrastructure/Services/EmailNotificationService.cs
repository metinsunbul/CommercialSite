using CommonLibrary.Interfaces;
using CommonLibrary.Models;
using CommonLibrary.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Infrastructure.Services;

public class EmailNotificationService : IEmailNotificationService
{
    private readonly ISendGridClient _sendGridClient;
    private readonly ILogger<EmailNotificationService> _logger;
    private readonly EmailSettings _settings;

    public EmailNotificationService(
        ISendGridClient sendGridClient,
        IOptions<EmailSettings> settings,
        ILogger<EmailNotificationService> logger)
    {
        _sendGridClient = sendGridClient ?? throw new ArgumentNullException(nameof(sendGridClient));
        _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<bool> SendEmailSafeAsync(Email email, CancellationToken cancellationToken = default)
    {
        try
        {
            var from = new EmailAddress(_settings.FromAddress, _settings.FromName);
            var to = new EmailAddress(email.To);

            var message = MailHelper.CreateSingleEmail(
                from,
                to,
                email.Subject,
                plainTextContent: null,
                htmlContent: email.Body);

            var response = await _sendGridClient.SendEmailAsync(message, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Body.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning(
                    "Email to {Recipient} with subject '{Subject}' could not be sent. Status: {StatusCode}, Details: {Error}",
                    email.To,
                    email.Subject,
                    response.StatusCode,
                    errorBody);

                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Recipient}: {Message}", email.To, ex.Message);
            return false;
        }
    }
}
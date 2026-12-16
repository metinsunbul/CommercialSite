using CommonLibrary.Models;

namespace CommonLibrary.Interfaces;
public interface IEmailNotificationService
{
    Task<bool> SendEmailSafeAsync(Email email, CancellationToken cancellationToken = default);
}

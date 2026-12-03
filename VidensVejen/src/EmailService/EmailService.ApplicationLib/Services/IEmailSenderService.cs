using EmailService.ApplicationLib.Dtos;

namespace EmailService.ApplicationLib.Services;

/// <summary>
/// Provides operations for sending email messages.
/// </summary>
public interface IEmailSenderService
{
    /// <summary>
    /// Sends an email asynchronously.
    /// </summary>
    /// <param name="email">The email details to send.</param>
    /// <returns>A task that represents the asynchronous send operation.</returns>
    Task SendAsync(SendEmailDto email);
}

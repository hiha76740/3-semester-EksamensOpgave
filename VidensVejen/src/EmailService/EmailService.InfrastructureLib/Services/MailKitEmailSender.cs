using EmailService.ApplicationLib.Dtos;
using EmailService.ApplicationLib.Services;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using MimeKit.Utils;

namespace EmailService.InfrastructureLib.Services;

/// <summary>
/// Sends email messages through an SMTP server using MailKit.
/// </summary>
/// <param name="appsettings">Provides the sender and SMTP configuration.</param>
/// <param name="logger">Records email delivery operations and errors.</param>
public class MailKitEmailSender(
    IConfiguration appsettings,
    ILogger<MailKitEmailSender> logger
    ) : IEmailSenderService
{
    async Task IEmailSenderService.SendAsync(SendEmailDto email)
    {
        try
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Creating message with subject {Subject} and to recipeient {RecipeitentMail}", email.Subject, email.Email);

            var message = new MimeMessage();

            var fromName = appsettings.GetValue<string>("SMTP:MailFromName") ?? throw new InvalidOperationException("From name is missing");
            var fromAddress = appsettings.GetValue<string>("SMTP:MailFromAddress") ?? throw new InvalidOperationException("From address is missing");

            message.From.Add(new MailboxAddress(fromName, fromAddress));
            message.To.Add(new MailboxAddress(email.Name, email.Email));
            message.Subject = email.Subject;

            var builder = new BodyBuilder();

            var logoPath = Path.Combine(AppContext.BaseDirectory, "Assets", "oekolariet-logo.png");

            var logo = builder.LinkedResources.Add(logoPath);
            logo.ContentId = MimeUtils.GenerateMessageId();

            builder.HtmlBody = email.Body.Replace("{{LogoCid}}", $"cid:{logo.ContentId}");

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();

            var smtpHost = appsettings.GetValue<string>("SMTP:Host") ?? throw new InvalidOperationException("SMTP Host is missing");
            var smtpPort = appsettings.GetValue<int>("SMTP:Port");

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Connecting to SMTP server {SmtpHost} on port {SmtpPort}", smtpHost, smtpPort);

            await client.ConnectAsync(
                smtpHost,
                smtpPort,
                SecureSocketOptions.None
                );

            logger.LogInformation("Sending email");

            await client.SendAsync(message);

            logger.LogInformation("Email send successfully, disconnecting from server");

            await client.DisconnectAsync(true);

            logger.LogInformation("Disconnected successfully");
        }
        catch (Exception ex)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.LogError("Exception error: {Error}", ex.Message);

                if (ex.InnerException != null)
                    logger.LogError("InnerException error: {Error}", ex.InnerException.Message);
            }

            throw;
        }
    }
}

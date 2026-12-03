using System.Globalization;
using System.Text;
using System.Text.Json;
using EmailService.ApplicationLib.Dtos;
using EmailService.ApplicationLib.Services;
using Microsoft.Extensions.Logging;
using VidensVejen.BuildingBlocksLib.Messaging.Outbox;
using VidensVejen.ContractsLib.Events;

namespace EmailService.ApplicationLib.Messaging.Inbox.Strategies;

/// <summary>
/// Sends a welcome and account confirmation email when a new user registers.
/// </summary>
/// <param name="emailSender">The email sender used to deliver confirmation messages.</param>
/// <param name="logger">The logger used to record message processing and errors.</param>
public class SendUserReqisteredEmailStrategy(
    IEmailSenderService emailSender,
    ILogger<SendUserReqisteredEmailStrategy> logger) : IInboxMessageStrategy
{
    string IInboxMessageStrategy.EventType => typeof(UserRegisteredIntegrationEvent).FullName!;

    async Task<OutboxMessage?> IInboxMessageStrategy.ApplyAsync(Guid eventId, string content, CancellationToken cancellationToken)
    {
        try
        {
            var integrationEvent = JsonSerializer.Deserialize<UserRegisteredIntegrationEvent>(content)
                ?? throw new InvalidOperationException($"Inbox event {eventId} is missing a event");

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Starting to send user confirmation for user: {Email}", integrationEvent.Email);

            var subject = $"Bekræftelse for bruger oprettelse";
            var name = $"{integrationEvent.Firstname} {integrationEvent.Surname}";

            var builder = new StringBuilder();

            builder.Append(CultureInfo.GetCultureInfo("da-DK"), $"<p>Hej {name}</p>");
            builder.Append("<br/>");
            builder.Append("<p>Velkommen til VidensVejen.</p>");
            builder.Append("<br/>");
            builder.Append("<p>Du er oprettet med følgende brugernavn:</p>");
            builder.Append(CultureInfo.GetCultureInfo("da-DK"), $"<h4>{integrationEvent.Email}</h4>");
            builder.Append("<br/>");
            builder.Append("<p>Der kan gå et par minutter før din konto er aktiv.</p>");
            builder.Append("<br/>");
            builder.Append("<img src=\"{{LogoCid}}\" alt=\"oekolariet\" width=\"200\">");

            var body = builder.ToString();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Sending user confirmation for user: {Email}", integrationEvent.Email);

            var emailDto = new SendEmailDto(name, integrationEvent.Email, subject, body);

            await emailSender.SendAsync(emailDto);

            return null;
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

using System.Text.Json;
using Dapr;
using Microsoft.AspNetCore.Mvc;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;
using VidensVejen.ContractsLib.Events;

namespace EmailService.Api.Controllers;


[ApiController]
public class UserEventsController(IInboxRepository inbox) : ControllerBase
{
    [Topic("pubsub", "user-registered")]
    [HttpPost("/events/user-registered")]
    [EndpointSummary("Send email to user")]
    [EndpointDescription("Sends a email when a new user is registered")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Event was succesfully saved in inbox")]
    public async Task<IActionResult> UserRegistered(UserRegisteredIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        var message = new InboxMessage
        {
            Id = integrationEvent.EventId,
            Type = integrationEvent.GetType().FullName!,
            Topic = "user-registered",
            Content = JsonSerializer.Serialize(integrationEvent),
            RecievedOnUtc = DateTime.UtcNow
        };

        await inbox.StoreIfMissingAsync(message, cancellationToken);

        return Ok();
    }
}

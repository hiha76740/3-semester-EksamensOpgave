using VidensVejen.BuildingBlocksLib.Messaging.Outbox;

namespace EmailService.ApplicationLib.Messaging.Inbox.Strategies;

/// <summary>
/// Defines how a received integration event is processed by its event type.
/// </summary>
public interface IInboxMessageStrategy
{
    /// <summary>
    /// The integration event type supported by this strategy.
    /// </summary>
    string EventType { get; }

    /// <summary>
    /// Applies the received event to the application state using its serialized payload.
    /// </summary>
    /// <param name="eventId">
    /// The integration event identifier used to locate or deduplicate the message.
    /// </param>
    /// <param name="content">
    /// The serialized integration event payload.
    /// </param>
    /// <param name="cancellationToken">
    /// The token used to cancel the operation.
    /// </param>
    /// <returns>
    /// The resulting outbox message, or null if no result is available.
    /// </returns>
    Task<OutboxMessage?> ApplyAsync(Guid eventId, string content, CancellationToken cancellationToken);
}

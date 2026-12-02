namespace StatisticsService.ApplicationLib.Messaging.Inbox.Strategies;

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
    /// A task that completes when the operation finishes.
    /// </returns>
    Task ApplyAsync(Guid eventId, string content, CancellationToken cancellationToken);
}

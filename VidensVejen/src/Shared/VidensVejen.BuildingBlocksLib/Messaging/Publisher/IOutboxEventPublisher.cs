namespace VidensVejen.BuildingBlocksLib.Messaging.Publisher;

/// <summary>
/// Defines how pending integration events are sent to the configured transport.
/// </summary>
public interface IOutboxEventPublisher
{
    /// <summary>
    /// Publishes the event to the specified topic.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the integration event payload.
    /// </typeparam>
    /// <param name="topic">
    /// The topic used by the operation.
    /// </param>
    /// <param name="integrationEvent">
    /// The integration event used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task PublishAsync<T>(string topic, T integrationEvent);
}

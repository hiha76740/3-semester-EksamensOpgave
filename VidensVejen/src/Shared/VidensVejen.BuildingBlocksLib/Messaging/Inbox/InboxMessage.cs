namespace VidensVejen.BuildingBlocksLib.Messaging.Inbox;

/// <summary>
/// Represents a received integration event tracked for processing.
/// </summary>
public class InboxMessage
{
    /// <summary>
    /// The unique identifier of this inbox message.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// The event type used to choose the inbox strategy.
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// The topic on which the integration event is published.
    /// </summary>
    public required string Topic { get; init; }

    /// <summary>
    /// The serialized integration event payload.
    /// </summary>
    public required string Content { get; init; }

    /// <summary>
    /// The UTC time when the inbox message was received.
    /// </summary>
    public DateTime RecievedOnUtc { get; init; }

    /// <summary>
    /// The UTC time when the inbox message was processed.
    /// </summary>
    public DateTime? ProccessedOnUtc { get; private set; }

    /// <summary>
    /// Marks the inbox message as processed at the supplied UTC time.
    /// </summary>
    public void SetProccesedAtUtc()
    {
        ProccessedOnUtc = DateTime.UtcNow;
    }
}

namespace VidensVejen.BuildingBlocksLib.Messaging.Outbox;

/// <summary>
/// Represents an integration event stored for later publication.
/// </summary>
public class OutboxMessage
{
    /// <summary>
    /// The unique identifier of this outbox message.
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
    /// The UTC time when the record was created.
    /// </summary>
    public DateTime CreatedAtUtc { get; init; }

    /// <summary>
    /// The UTC time when the message was published.
    /// </summary>
    public DateTime? PublishedAtUtc { get; private set; }

    /// <summary>
    /// Marks the outbox message as published at the supplied UTC time.
    /// </summary>
    public void SetPublishAtUtc()
    {
        PublishedAtUtc = DateTime.UtcNow;
    }
}

namespace VidensVejen.BuildingBlocksLib.Messaging.Inbox;

/// <summary>
/// Defines persistence operations for inbox messages.
/// </summary>
public interface IInboxRepository
{
    /// <summary>
    /// Stores the message only when its identifier has not already been recorded.
    /// </summary>
    /// <param name="message">
    /// The message used by the operation.
    /// </param>
    /// <param name="cancellationToken">
    /// The token used to cancel the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task StoreIfMissingAsync(InboxMessage message, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves identifiers for messages waiting to be processed.
    /// </summary>
    /// <param name="limit">
    /// The limit used by the operation.
    /// </param>
    /// <param name="cancellationToken">
    /// The token used to cancel the operation.
    /// </param>
    /// <returns>
    /// The matching guid entries.
    /// </returns>
    Task<IReadOnlyList<Guid>> GetPendingIdsAsync(int limit, CancellationToken cancellationToken);

    /// <summary>
    /// Finds a matching inbox messages in the store.
    /// </summary>
    /// <param name="eventId">
    /// The integration event identifier used to locate or deduplicate the message.
    /// </param>
    /// <param name="cancellationToken">
    /// The token used to cancel the operation.
    /// </param>
    /// <returns>
    /// The resulting inbox message, or null if no result is available.
    /// </returns>
    Task<InboxMessage?> FindAsync(Guid eventId, CancellationToken cancellationToken);
}

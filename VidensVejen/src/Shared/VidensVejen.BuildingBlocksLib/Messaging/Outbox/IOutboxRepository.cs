namespace VidensVejen.BuildingBlocksLib.Messaging.Outbox;

/// <summary>
/// Defines persistence operations for outbox messages.
/// </summary>
public interface IOutboxRepository
{
    /// <summary>
    /// Adds the outbox messages to the store.
    /// </summary>
    /// <param name="outboxMessage">
    /// The outbox message used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task AddAsync(OutboxMessage outboxMessage);
    /// <summary>
    /// Finds a matching outbox messages in the store.
    /// </summary>
    /// <param name="eventId">
    /// The integration event identifier used to locate or deduplicate the message.
    /// </param>
    /// <param name="cancellationToken">
    /// The token used to cancel the operation.
    /// </param>
    /// <returns>
    /// The resulting outbox message, or null if no result is available.
    /// </returns>
    Task<OutboxMessage?> FindAsync(Guid eventId, CancellationToken cancellationToken);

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
}

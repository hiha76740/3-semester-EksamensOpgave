using System.Data;
using GameService.ApplicationLib.Messaging.Inbox.Strategies;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;
using VidensVejen.BuildingBlocksLib.Messaging.Outbox;
using VidensVejen.BuildingBlocksLib.UnitOfWork;
using VidensVejen.SharedKernelLib.Exceptions;

namespace GameService.ApplicationLib.Messaging.Inbox.Handlers;

/// <summary>
/// Processes a stored integration event using the strategy registered for its type.
/// </summary>
/// <param name="inbox">
/// The inbox store used to retrieve and track received integration messages.
/// </param>
/// <param name="outbox">
/// The outbox store used to queue integration messages.
/// </param>
/// <param name="unitOfWork">
/// The unit of work used to coordinate persistence and transactions.
/// </param>
/// <param name="strategies">
/// The handlers available for processing the supported integration event types.
/// </param>
public class ProcessInboxMessageHandler(
    IInboxRepository inbox,
    IOutboxRepository outbox,
    IUnitOfWork unitOfWork,
    IEnumerable<IInboxMessageStrategy> strategies
    )
{

    private readonly Dictionary<string, IInboxMessageStrategy> _strategiesByEventType =
        strategies.ToDictionary(
            strategy => strategy.EventType,
            StringComparer.Ordinal
            );

    /// <summary>
    /// Processes a stored integration event using the strategy registered for its type.
    /// </summary>
    /// <param name="eventId">
    /// The integration event identifier used to locate or deduplicate the message.
    /// </param>
    /// <param name="cancellationToken">
    /// The token used to cancel the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// No inbox strategy is registered for the event type.
    /// </exception>
    /// <exception cref="NotFoundException">
    /// The configured strategy cannot find an entity required by the event.
    /// </exception>
    public async Task HandleAsync(
        Guid eventId,
        CancellationToken cancellationToken
        )
    {
        unitOfWork.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            var message = await inbox.FindAsync(eventId, cancellationToken);

            if (message == null || message.ProccessedOnUtc.HasValue)
            {
                unitOfWork.Commit();
                return;
            }

            if (_strategiesByEventType.TryGetValue(message.Type, out var strategy) == false)
            {
                throw new InvalidOperationException($"No inbox-strategy for the type '{message.Type}' on event '{eventId}'.");
            }

            var outboxMessage = await strategy.ApplyAsync(message.Id, message.Content, cancellationToken);


            message.SetProccesedAtUtc();

            if (outboxMessage != null)
                await outbox.AddAsync(outboxMessage);

            await unitOfWork.SaveChangesAsync();
            unitOfWork.Commit();

        }
        catch (Exception)
        {
            unitOfWork.Rollback();
            throw;
        }

    }
}

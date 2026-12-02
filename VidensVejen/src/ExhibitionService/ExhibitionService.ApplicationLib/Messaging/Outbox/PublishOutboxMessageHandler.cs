using System.Text.Json;
using VidensVejen.BuildingBlocksLib.Messaging.Outbox;
using VidensVejen.BuildingBlocksLib.Messaging.Publisher;
using VidensVejen.BuildingBlocksLib.UnitOfWork;
using VidensVejen.ContractsLib;

namespace ExhibitionService.ApplicationLib.Messaging.Outbox;

/// <summary>
/// Publishes a pending outbox message to its configured topic.
/// </summary>
/// <param name="outbox">
/// The outbox store used to queue integration messages.
/// </param>
/// <param name="unitOfWork">
/// The unit of work used to coordinate persistence and transactions.
/// </param>
/// <param name="eventPublisher">
/// The publisher used to send the integration event.
/// </param>
public sealed class PublishOutboxMessageHandler(
    IOutboxRepository outbox,
    IUnitOfWork unitOfWork,
    IOutboxEventPublisher eventPublisher
    )
{
    /// <summary>
    /// Publishes a pending outbox message to its configured topic.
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
    public async Task HandleAsync(
        Guid eventId,
        CancellationToken cancellationToken
        )
    {
        var message = await outbox.FindAsync(eventId, cancellationToken);

        if (message == null || message.PublishedAtUtc.HasValue)
        {
            return;
        }

        var messageType = AssemblyReference.Assembly.GetType(message.Type)!;
        var deserializedMessage = JsonSerializer.Deserialize(message.Content, messageType)!;

        await eventPublisher.PublishAsync(message.Topic, deserializedMessage);

        message.SetPublishAtUtc();

        await unitOfWork.SaveChangesAsync();
    }
}

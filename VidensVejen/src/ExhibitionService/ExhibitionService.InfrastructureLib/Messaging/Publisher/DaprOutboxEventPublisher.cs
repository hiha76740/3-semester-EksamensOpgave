using Dapr.Client;
using VidensVejen.BuildingBlocksLib.Messaging.Publisher;

namespace ExhibitionService.InfrastructureLib.Messaging.Publisher;

/// <summary>
/// Publishes pending integration events through Dapr pub/sub.
/// </summary>
/// <param name="daprClient">
/// The Dapr client used to communicate with the configured Dapr components.
/// </param>
public class DaprOutboxEventPublisher(DaprClient daprClient) : IOutboxEventPublisher
{
    Task IOutboxEventPublisher.PublishAsync<T>(string topic, T integrationEvent)
    {
        return daprClient.PublishEventAsync(
            "pubsub",
            topic,
            integrationEvent);
    }
}

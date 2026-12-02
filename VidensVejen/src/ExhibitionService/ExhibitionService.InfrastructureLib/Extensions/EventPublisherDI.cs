using ExhibitionService.InfrastructureLib.Messaging.Publisher;
using Microsoft.Extensions.DependencyInjection;
using VidensVejen.BuildingBlocksLib.Messaging.Publisher;

namespace ExhibitionService.InfrastructureLib.Extensions;


/// <summary>
/// Provides extension methods to configure event publisher for ExhibitionService.
/// </summary>
public static class EventPublisherDI
{
    /// <summary>
    /// Registers the event publisher for ExhibitionService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddEventPublisherDI(this IServiceCollection services)
    {
        services.AddScoped<IOutboxEventPublisher, DaprOutboxEventPublisher>();

        return services;
    }
}

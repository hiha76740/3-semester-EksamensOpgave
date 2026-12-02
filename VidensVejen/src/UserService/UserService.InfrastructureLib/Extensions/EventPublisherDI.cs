using Microsoft.Extensions.DependencyInjection;
using UserService.InfrastructureLib.Messaging.Publisher;
using VidensVejen.BuildingBlocksLib.Messaging.Publisher;

namespace UserService.InfrastructureLib.Extensions;


/// <summary>
/// Provides extension methods to configure event publisher for UserService.
/// </summary>
public static class EventPublisherDI
{
    /// <summary>
    /// Registers the event publisher for UserService in the dependency injection container.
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

using ExhibitionService.InfrastructureLib.Messaging.Outbox;
using Microsoft.Extensions.DependencyInjection;

namespace ExhibitionService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure background worker for ExhibitionService.
/// </summary>
public static class BackgroundWorkerDI
{
    /// <summary>
    /// Registers background workers for ExhibitionService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddBackgroundWorkerDI(this IServiceCollection services)
    {
        services.AddHostedService<OutboxWorker>();

        return services;
    }
}

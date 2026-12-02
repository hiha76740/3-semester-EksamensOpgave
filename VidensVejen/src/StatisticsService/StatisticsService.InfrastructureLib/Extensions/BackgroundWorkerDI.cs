using Microsoft.Extensions.DependencyInjection;
using StatisticsService.InfrastructureLib.Messaging.Inbox;

namespace StatisticsService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure background worker for StatisticsService.
/// </summary>
public static class BackgroundWorkerDI
{
    /// <summary>
    /// Registers background workers for StatisticsService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddBackgroundWorkerDI(this IServiceCollection services)
    {
        services.AddHostedService<InboxWorker>();

        return services;
    }
}

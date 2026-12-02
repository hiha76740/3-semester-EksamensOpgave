using AuthService.InfrastructureLib.Messaging.Inbox;
using AuthService.InfrastructureLib.Messaging.Outbox;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure background workers for AuthService.
/// </summary>
public static class BackgroundWorkersDI
{
    /// <summary>
    /// Registers background workers for AuthService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddBackgroundWorkersDI(this IServiceCollection services)
    {
        services.AddHostedService<OutboxWorker>();
        services.AddHostedService<InboxWorker>();

        return services;
    }
}

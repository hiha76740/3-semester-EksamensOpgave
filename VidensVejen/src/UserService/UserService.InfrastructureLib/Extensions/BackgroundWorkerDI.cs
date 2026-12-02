using Microsoft.Extensions.DependencyInjection;
using UserService.InfrastructureLib.Messaging.Inbox;
using UserService.InfrastructureLib.Messaging.Outbox;

namespace UserService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure background worker for UserService.
/// </summary>
public static class BackgroundWorkerDI
{
    /// <summary>
    /// Registers background workers for UserService in the dependency injection container.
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
        services.AddHostedService<OutboxWorker>();

        return services;
    }
}

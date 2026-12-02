using Microsoft.Extensions.DependencyInjection;
using UserService.ApplicationLib.Repositories;
using UserService.InfrastructureLib.Repositories;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;
using VidensVejen.BuildingBlocksLib.Messaging.Outbox;

namespace UserService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure repository for UserService.
/// </summary>
public static class RepositoryDI
{
    /// <summary>
    /// Registers repositories for UserService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddRepositoryDI(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped<IInboxRepository, InboxRepository>();

        return services;
    }
}

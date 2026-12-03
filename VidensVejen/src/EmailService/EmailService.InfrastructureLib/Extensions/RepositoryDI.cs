using EmailService.InfrastructureLib.Repositories;
using Microsoft.Extensions.DependencyInjection;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;

namespace EmailService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure repository for AuthService.
/// </summary>
public static class RepositoryDI
{
    /// <summary>
    /// Registers repositories for AuthService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddRepositoryDI(this IServiceCollection services)
    {
        services.AddScoped<IInboxRepository, InboxRepository>();

        return services;
    }
}

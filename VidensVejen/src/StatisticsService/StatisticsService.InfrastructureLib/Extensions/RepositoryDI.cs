using Microsoft.Extensions.DependencyInjection;
using StatisticsService.ApplicationLib.Repositories;
using StatisticsService.InfrastructureLib.Repositories;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;

namespace StatisticsService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure repository for StatisticsService.
/// </summary>
public static class RepositoryDI
{
    /// <summary>
    /// Registers repositories for StatisticsService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddRepositoryDI(this IServiceCollection services)
    {
        services.AddScoped<IGameResultRepository, GameResultRepository>();
        services.AddScoped<IInboxRepository, InboxRepository>();

        return services;
    }
}

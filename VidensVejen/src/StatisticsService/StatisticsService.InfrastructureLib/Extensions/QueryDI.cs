using Microsoft.Extensions.DependencyInjection;
using StatisticsService.FacadeLib.Queries.Interfaces;
using StatisticsService.InfrastructureLib.QueryHandlers;

namespace StatisticsService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure queries for StatisticsService.
/// </summary>
public static class QueryDI
{
    /// <summary>
    /// Registers query handlers for StatisticsService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddQueryDI(this IServiceCollection services)
    {
        services.AddScoped<IGameResultQueries, GameResultQueryHandlerIMPL>();

        return services;
    }
}

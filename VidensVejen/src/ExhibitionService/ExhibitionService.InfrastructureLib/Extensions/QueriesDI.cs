using ExhibitionService.FacadeLib.Queries.Interfaces;
using ExhibitionService.InfrastructureLib.QueryHandlers;
using Microsoft.Extensions.DependencyInjection;

namespace ExhibitionService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure queries for ExhibitionService.
/// </summary>
public static class QueriesDI
{
    /// <summary>
    /// Registers query handlers for ExhibitionService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddQueriesDI(this IServiceCollection services)
    {
        services.AddScoped<IExhibitionQueries, ExhibitionQueryHandlerIMPL>();
        services.AddScoped<IExhibitionDraftQueries, ExhibitionDraftQueryHandlerIMPL>();

        return services;
    }
}

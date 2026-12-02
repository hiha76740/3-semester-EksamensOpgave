using ImageService.FacadeLib.Queries.Interfaces;
using ImageService.InfrastructureLib.QueryHandlers;
using Microsoft.Extensions.DependencyInjection;

namespace ImageService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure queries for ImageService.
/// </summary>
public static class QueryDI
{
    /// <summary>
    /// Registers query handlers for ImageService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddQueryDI(this IServiceCollection services)
    {
        services.AddScoped<IImageQueries, ImageQueryHandlerIMPL>();

        return services;
    }
}

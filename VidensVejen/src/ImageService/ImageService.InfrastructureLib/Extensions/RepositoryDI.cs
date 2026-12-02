using ImageService.ApplicationLib.Repositories;
using ImageService.InfrastructureLib.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ImageService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure repository for ImageService.
/// </summary>
public static class RepositoryDI
{
    /// <summary>
    /// Registers repositories for ImageService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddRepositoryDI(this IServiceCollection services)
    {
        services.AddScoped<IImageRepository, ImageRepository>();

        return services;
    }
}

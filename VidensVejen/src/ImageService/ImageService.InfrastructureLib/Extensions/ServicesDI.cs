using ImageService.ApplicationLib.Services;
using ImageService.InfrastructureLib.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ImageService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure services for ImageService.
/// </summary>
public static class ServicesDI
{
    /// <summary>
    /// Registers internal services for ImageService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddInternalServicesDI(this IServiceCollection services)
    {
        services.AddScoped<IExhibitionService, ExhibitionService>();

        return services;
    }
}

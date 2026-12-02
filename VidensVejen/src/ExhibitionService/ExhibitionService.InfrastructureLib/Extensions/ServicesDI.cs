using ExhibitionService.ApplicationLib.Services;
using ExhibitionService.InfrastructureLib.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ExhibitionService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure services for ExhibitionService.
/// </summary>
public static class ServicesDI
{
    /// <summary>
    /// Registers services for ExhibitionService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddServicesDI(this IServiceCollection services)
    {
        services.AddScoped<IImageService, ImageService>();

        return services;
    }
}

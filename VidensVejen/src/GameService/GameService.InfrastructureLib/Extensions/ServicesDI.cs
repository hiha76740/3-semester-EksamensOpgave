using GameService.ApplicationLib.Services;
using GameService.InfrastructureLib.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GameService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure services for GameService.
/// </summary>
public static class ServicesDI
{
    /// <summary>
    /// Registers internal services for GameService in the dependency injection container.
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

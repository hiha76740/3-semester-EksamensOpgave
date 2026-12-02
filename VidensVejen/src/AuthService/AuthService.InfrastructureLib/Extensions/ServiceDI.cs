using AuthService.ApplicationLib.Authentication;
using AuthService.InfrastructureLib.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure service for AuthService.
/// </summary>
public static class ServiceDI
{
    /// <summary>
    /// Registers application services for AuthService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddServiceDI(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHashService, PasswordHashService>();

        return services;
    }
}

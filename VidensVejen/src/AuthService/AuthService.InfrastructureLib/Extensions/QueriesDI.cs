using AuthService.FacadeLib.Queries.Interfaces;
using AuthService.InfrastructureLib.QueryHandlers;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure queries for AuthService.
/// </summary>
public static class QueriesDI
{
    /// <summary>
    /// Registers query handlers for AuthService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddQueriesDI(this IServiceCollection services)
    {
        services.AddScoped<IAuthUsersQueries, AuthUserQueryHandlerIMPL>();
        services.AddScoped<IPermissionsQueries, PermissionQueryHandlerIMPL>();

        return services;
    }
}

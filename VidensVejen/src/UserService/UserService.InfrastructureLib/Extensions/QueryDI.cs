using Microsoft.Extensions.DependencyInjection;
using UserService.FacadeLib.Queries.Interfaces;
using UserService.InfrastructureLib.QueryHandlers;

namespace UserService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure queries for UserService.
/// </summary>
public static class QueryDI
{
    /// <summary>
    /// Registers query handlers for UserService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddQueryDI(this IServiceCollection services)
    {
        services.AddScoped<IUserQueries, UserQueryHandlerIMPL>();

        return services;
    }
}

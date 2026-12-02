using GameService.FacadeLib.Queries.Interfaces;
using GameService.InfrastructureLib.QueryHandlers;
using Microsoft.Extensions.DependencyInjection;

namespace GameService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure queries for GameService.
/// </summary>
public static class QueryDI
{
    /// <summary>
    /// Registers query handlers for GameService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddQueryDI(this IServiceCollection services)
    {
        services.AddScoped<IQuizQueries, QuizQueryHandlerIMPL>();
        services.AddScoped<IQuizDraftQueries, QuizDraftQueryHandlerIMPL>();

        return services;
    }
}

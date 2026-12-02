using Microsoft.Extensions.DependencyInjection;
using StatisticsService.ApplicationLib.Messaging.Inbox.Handlers;

namespace StatisticsService.ApplicationLib.Extensions;

/// <summary>
/// Provides extension methods to configure handler for StatisticsService.
/// </summary>
public static class HandlerDI
{
    /// <summary>
    /// Registers application handlers for StatisticsService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddHandlerDI(this IServiceCollection services)
    {
        services.AddScoped<ProcessInboxMessageHandler>();

        return services;
    }
}

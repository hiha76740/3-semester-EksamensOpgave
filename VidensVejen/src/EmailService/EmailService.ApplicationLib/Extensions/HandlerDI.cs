using EmailService.ApplicationLib.Messaging.Inbox.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace EmailService.ApplicationLib.Extensions;

/// <summary>
/// Provides extension methods to configure handler for AuthService.
/// </summary>
public static class HandlerDI
{
    /// <summary>
    /// Registers application handlers for AuthService in the dependency injection container.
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

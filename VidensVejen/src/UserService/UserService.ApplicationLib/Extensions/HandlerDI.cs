using Microsoft.Extensions.DependencyInjection;
using UserService.ApplicationLib.Handlers;
using UserService.ApplicationLib.Messaging.Inbox.Handlers;
using UserService.ApplicationLib.Messaging.Outbox;
using UserService.FacadeLib.Commands.Interfaces;

namespace UserService.ApplicationLib.Extensions;

/// <summary>
/// Provides extension methods to configure handler for UserService.
/// </summary>
public static class HandlerDI
{
    /// <summary>
    /// Registers application handlers for UserService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddHandlerDI(this IServiceCollection services)
    {
        services.AddScoped<IUpdateUserHandler, UpdateUserHandler>();
        services.AddScoped<ProcessInboxMessageHandler>();
        services.AddScoped<PublishOutboxMessageHandler>();

        return services;
    }
}

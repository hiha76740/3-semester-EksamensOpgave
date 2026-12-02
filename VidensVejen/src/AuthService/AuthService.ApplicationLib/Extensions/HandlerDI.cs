using AuthService.ApplicationLib.Handlers.Authentication;
using AuthService.ApplicationLib.Handlers.Users;
using AuthService.ApplicationLib.Messaging.Inbox.Handlers;
using AuthService.ApplicationLib.Messaging.Outbox;
using AuthService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService.ApplicationLib.Extensions;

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
        services.AddScoped<IRegisterUserHandler, RegisterUserHandler>();
        services.AddScoped<IDeleteUserHandler, DeleteUserHandler>();
        services.AddScoped<IUpdateUserEmailHandler, UpdateUserEmailHandler>();
        services.AddScoped<IUpdateUserPasswordHandler, UpdateUserPasswordHandler>();
        services.AddScoped<IUpdateUserPermissionsHandler, UpdateUserPermissionsHandler>();

        services.AddScoped<ILoginUserHandler, LoginUserHandler>();
        services.AddScoped<IRefreshTokenHandler, RefreshTokenHandler>();

        services.AddScoped<PublishOutboxMessageHandler>();
        services.AddScoped<ProcessInboxMessageHandler>();

        return services;
    }
}

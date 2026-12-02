using Microsoft.Extensions.DependencyInjection;
using UserService.ApplicationLib.Messaging.Inbox.Strategies;

namespace UserService.ApplicationLib.Extensions;

/// <summary>
/// Provides extension methods to configure inbox strategies for UserService.
/// </summary>
public static class InboxStrategiesDI
{
    /// <summary>
    /// Registers inbox strategies for UserService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddInboxStrategiesDI(this IServiceCollection services)
    {
        services.AddScoped<IInboxMessageStrategy, CreateUserInboxStrategy>();
        services.AddScoped<IInboxMessageStrategy, DeleteUserInboxStrategy>();
        services.AddScoped<IInboxMessageStrategy, UpdateUserEmailInboxStrategy>();

        return services;
    }
}

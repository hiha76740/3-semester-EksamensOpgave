using AuthService.ApplicationLib.Messaging.Inbox.Strategies;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService.ApplicationLib.Extensions;

/// <summary>
/// Provides extension methods to configure inbox strategies for AuthService.
/// </summary>
public static class InboxStrategiesDI
{
    /// <summary>
    /// Registers inbox strategies for AuthService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddInboxStrategiesDI(this IServiceCollection services)
    {
        services.AddScoped<IInboxMessageStrategy, ActivateUserInboxStrategy>();

        return services;
    }
}

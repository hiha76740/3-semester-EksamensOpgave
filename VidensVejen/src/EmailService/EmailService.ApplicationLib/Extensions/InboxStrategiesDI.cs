using EmailService.ApplicationLib.Messaging.Inbox.Strategies;
using Microsoft.Extensions.DependencyInjection;

namespace EmailService.ApplicationLib.Extensions;

/// <summary>
/// Registers inbox message strategies with the dependency injection service collection.
/// </summary>
public static class InboxStrategiesDI
{
    /// <summary>
    /// Adds inbox message strategies to the service collection.
    /// </summary>
    /// <param name="services">The service collection to add the inbox message strategies to.</param>
    /// <returns>The same service collection with the inbox message strategies registered.</returns>
    public static IServiceCollection AddInboxStrategiesDI(this IServiceCollection services)
    {
        services.AddScoped<IInboxMessageStrategy, SendUserReqisteredEmailStrategy>();

        return services;
    }
}

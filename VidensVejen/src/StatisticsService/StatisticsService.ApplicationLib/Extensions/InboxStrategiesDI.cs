using Microsoft.Extensions.DependencyInjection;
using StatisticsService.ApplicationLib.Messaging.Inbox.Strategies;

namespace StatisticsService.ApplicationLib.Extensions;

/// <summary>
/// Provides extension methods to configure inbox strategies for StatisticsService.
/// </summary>
public static class InboxStrategiesDI
{
    /// <summary>
    /// Registers inbox strategies for StatisticsService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddInboxStrategiesDI(this IServiceCollection services)
    {
        services.AddScoped<IInboxMessageStrategy, GameCompletedInboxStrategy>();

        return services;
    }
}

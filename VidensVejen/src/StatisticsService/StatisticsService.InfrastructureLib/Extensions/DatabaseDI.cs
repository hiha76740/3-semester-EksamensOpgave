using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StatisticsService.InfrastructureLib.Persistence;

namespace StatisticsService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure database for StatisticsService.
/// </summary>
public static class DatabaseDI
{
    /// <summary>
    /// Registers database access for StatisticsService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <param name="configuration">
    /// The application configuration used to read the service settings.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddDatabaseDI(this IServiceCollection services, IConfiguration configuration)
    {
        var conn = configuration.GetConnectionString("StatisticsDb");
        services.AddDbContext<StatisticsDbContext>(options =>
        options.UseSqlServer(conn));

        return services;
    }

    /// <summary>
    /// Applies pending database migrations for the service.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    public static void ApplyDatabaseMigrations(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<StatisticsDbContext>();
        context.Database.Migrate();
    }
}

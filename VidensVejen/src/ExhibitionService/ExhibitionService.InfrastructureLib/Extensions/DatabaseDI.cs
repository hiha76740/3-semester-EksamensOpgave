using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ExhibitionService.InfrastructureLib.Persistence;

namespace ExhibitionService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure database for ExhibitionService.
/// </summary>
public static class DatabaseDI
{
    /// <summary>
    /// Registers database access for ExhibitionService in the dependency injection container.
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
        var conn = configuration.GetConnectionString("ExhibitionDb");
        services.AddDbContext<ExhibitionDbContext>(options =>
        options.UseSqlServer(conn));

        return services;
    }

    /// <summary>
    /// Applies pending EF Core migrations to this service's database.
    /// </summary>
    /// <param name="services">
    /// The application service provider.
    /// </param>
    public static void ApplyDatabaseMigrations(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ExhibitionDbContext>();
        context.Database.Migrate();
    }
}

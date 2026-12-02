using Microsoft.EntityFrameworkCore;
using StatisticsService.DomainLib.Entities;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;

namespace StatisticsService.InfrastructureLib.Persistence;

/// <summary>
/// Tracks changes and maps the entities stored by StatisticsService to the database.
/// </summary>
public class StatisticsDbContext : DbContext
{
    /// <summary>
    /// The database set for game results.
    /// </summary>
    public DbSet<GameResult> GameResults { get; set; }
    /// <summary>
    /// The database set for inbox messages.
    /// </summary>
    public DbSet<InboxMessage> Inbox { get; set; }

    /// <summary>
    /// Initializes the statistics db context with its supplied dependencies.
    /// </summary>
    /// <param name="options">
    /// The options used by the operation.
    /// </param>
    public StatisticsDbContext(DbContextOptions<StatisticsDbContext> options) : base(options) { }

    /// <summary>
    /// Configures the Entity Framework Core model for this database context.
    /// </summary>
    /// <param name="modelBuilder">
    /// The model builder used by the operation.
    /// </param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StatisticsDbContext).Assembly);
    }
}

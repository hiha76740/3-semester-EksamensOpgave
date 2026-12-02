using Microsoft.EntityFrameworkCore;
using UserService.DomainLib.Entities;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;
using VidensVejen.BuildingBlocksLib.Messaging.Outbox;

namespace UserService.InfrastructureLib.Persistence;

/// <summary>
/// Tracks changes and maps the entities stored by UserService to the database.
/// </summary>
public class UserDbContext : DbContext
{
    /// <summary>
    /// The database set for users.
    /// </summary>
    public DbSet<User> Users { get; set; }
    /// <summary>
    /// The database set for outbox messages.
    /// </summary>
    public DbSet<OutboxMessage> Outbox { get; set; }
    /// <summary>
    /// The database set for inbox messages.
    /// </summary>
    public DbSet<InboxMessage> Inbox { get; set; }

    /// <summary>
    /// Initializes the user db context with its supplied dependencies.
    /// </summary>
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

    /// <summary>
    /// Configures the Entity Framework Core model for this database context.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserDbContext).Assembly);
    }
}

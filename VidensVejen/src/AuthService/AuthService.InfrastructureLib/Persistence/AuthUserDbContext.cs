using AuthService.DomainLib.Entities;
using Microsoft.EntityFrameworkCore;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;
using VidensVejen.BuildingBlocksLib.Messaging.Outbox;

namespace AuthService.InfrastructureLib.Persistence;

/// <summary>
/// Tracks changes and maps the entities stored by AuthService to the database.
/// </summary>
public class AuthUserDbContext : DbContext
{
    /// <summary>
    /// The database set for sign-in accounts.
    /// </summary>
    public DbSet<AuthUser> AuthUsers { get; set; }
    /// <summary>
    /// The permissions assigned to the sign-in account.
    /// </summary>
    public DbSet<AccessPermission> Permissions { get; set; }
    /// <summary>
    /// The database set for outbox messages.
    /// </summary>
    public DbSet<OutboxMessage> Outbox { get; set; }
    /// <summary>
    /// The database set for inbox messages.
    /// </summary>
    public DbSet<InboxMessage> Inbox { get; set; }

    /// <summary>
    /// Initializes the auth user db context with its supplied dependencies.
    /// </summary>
    public AuthUserDbContext(DbContextOptions<AuthUserDbContext> options) : base(options) { }

    /// <summary>
    /// Configures the Entity Framework Core model for this database context.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuthUserDbContext).Assembly);
    }
}

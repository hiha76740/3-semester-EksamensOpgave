using Microsoft.EntityFrameworkCore;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;

namespace EmailService.InfrastructureLib.Persistence;

public class EmailDbContext : DbContext
{
    /// <summary>
    /// The database set for inbox messages.
    /// </summary>
    public DbSet<InboxMessage> Inbox { get; set; }

    /// <summary>
    /// Initializes the email db context with its supplied dependencies.
    /// </summary>
    public EmailDbContext(DbContextOptions<EmailDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EmailDbContext).Assembly);
    }
}

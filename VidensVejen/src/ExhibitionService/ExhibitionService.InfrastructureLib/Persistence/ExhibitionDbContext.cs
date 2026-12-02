using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.Entities.Exhibitions;
using Microsoft.EntityFrameworkCore;
using VidensVejen.BuildingBlocksLib.Messaging.Outbox;

namespace ExhibitionService.InfrastructureLib.Persistence;

/// <summary>
/// Tracks changes and maps the entities stored by ExhibitionService to the database.
/// </summary>
public class ExhibitionDbContext : DbContext
{
    /// <summary>
    /// The database set for exhibitions.
    /// </summary>
    public DbSet<Exhibition> Exhibitions { get; set; }
    /// <summary>
    /// The database set for subjects.
    /// </summary>
    public DbSet<Subject> Subjects { get; set; }
    /// <summary>
    /// The database set for exhibition drafts.
    /// </summary>
    public DbSet<ExhibitionDraft> ExhibitionDrafts { get; set; }
    /// <summary>
    /// The database set for subject drafts.
    /// </summary>
    public DbSet<SubjectDraft> SubjectDrafts { get; set; }
    /// <summary>
    /// The database set for outbox messages.
    /// </summary>
    public DbSet<OutboxMessage> Outbox { get; set; }


    /// <summary>
    /// Initializes the exhibition db context with its supplied dependencies.
    /// </summary>
    public ExhibitionDbContext(DbContextOptions<ExhibitionDbContext> options) : base(options) { }

    /// <summary>
    /// Configures the Entity Framework Core model for this database context.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ExhibitionDbContext).Assembly);
    }
}

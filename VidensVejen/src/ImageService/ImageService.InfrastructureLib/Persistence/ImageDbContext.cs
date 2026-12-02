using ImageService.DomainLib.Entities;
using Microsoft.EntityFrameworkCore;

namespace ImageService.InfrastructureLib.Persistence;

/// <summary>
/// Tracks changes and maps the entities stored by ImageService to the database.
/// </summary>
public class ImageDbContext : DbContext
{
    /// <summary>
    /// The database set for images.
    /// </summary>
    public DbSet<Image> Images { get; set; }

    /// <summary>
    /// Initializes the image db context with its supplied dependencies.
    /// </summary>
    public ImageDbContext(DbContextOptions<ImageDbContext> options) : base(options) { }

    /// <summary>
    /// Configures the Entity Framework Core model for this database context.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ImageDbContext).Assembly);
    }
}

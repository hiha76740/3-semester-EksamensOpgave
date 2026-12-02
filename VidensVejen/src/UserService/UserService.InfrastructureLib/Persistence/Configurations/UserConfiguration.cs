using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserService.DomainLib.Entities;
using UserService.DomainLib.ValueObjects;
using VidensVejen.ContractsLib;

namespace UserService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Defines the Entity Framework Core mapping for user.
/// </summary>
internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    void IEntityTypeConfiguration<User>.Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
            id => id.Value,
            value => new UserId(value));

        builder.Property(x => x.EmailAddress)
        .HasConversion(
            email => email.Value,
            value => new Email(value))
        .HasMaxLength(254)
        .IsRequired();

        builder.HasIndex(x => x.EmailAddress)
            .IsUnique();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
    }

    /// <summary>
    /// Performs the seed admin operation.
    /// </summary>
    internal static void SeedAdmin(UserDbContext context, string email)
    {
        var id = new UserId(BootstrapAdmin.Id);
        if (context.Users.Any(user => user.Id == id))
        {
            return;
        }

        context.Users.Add(User.Create(id, "Admin", "VidensVejen", email));
        context.SaveChanges();
    }
}

using ExhibitionService.DomainLib.Entities.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExhibitionService.InfrastructureLib.Persistence.Configurations;

internal sealed class ExhibitionConfiguration : IEntityTypeConfiguration<Exhibition>
{
    void IEntityTypeConfiguration<Exhibition>.Configure(EntityTypeBuilder<Exhibition> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasConversion(
            id => id.Value,
            value => new ExhibitionId(value));

        builder.Property(e => e.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.Theme.MascotImage)
            .HasConversion(
            id => id.Value,
            value => new ImageId(value));

        builder.Property(e => e.Theme.FrameImage)
            .HasConversion(
            id => id.Value,
            value => new ImageId(value));

        builder.Property(e => e.Theme.FontKey)
            .HasMaxLength(50);

        builder.ComplexProperty(e => e.Theme,
            t => t.ToJson());

        builder.HasMany(e => e.Subjects)
            .WithOne()
            .HasForeignKey("ExhibitionId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
    }
}

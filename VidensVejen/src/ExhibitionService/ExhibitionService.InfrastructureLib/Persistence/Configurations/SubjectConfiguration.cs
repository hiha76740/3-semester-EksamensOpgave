using ExhibitionService.DomainLib.Entities.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExhibitionService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Defines the Entity Framework Core mapping for subject.
/// </summary>
internal sealed class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    void IEntityTypeConfiguration<Subject>.Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasConversion(
                id => id.Value,
                value => new SubjectId(value));

        builder.Property(s => s.QuizId)
            .HasConversion(
                id => id!.Value,
                value => new QuizId(value));

        builder.Property(s => s.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(s => s.TitleEn)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(s => s.Slug)
            .IsRequired();

        builder.Property(s => s.Description)
            .HasMaxLength(700)
            .IsRequired();

        builder.Property(s => s.DescriptionEn)
            .HasMaxLength(700)
            .IsRequired();

        builder.Property(sd => sd.Position)
            .IsRequired();

        builder.ComplexProperty(s => s.Theme, theme =>
        {
            theme.Property(t => t.ButtonColor)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsRequired();

            theme.Property(t => t.Layout)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasDefaultValue("buttons")
                .IsRequired();

            theme.Property(t => t.TextColor)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsRequired();
        });

        builder.OwnsMany(s => s.Topics, topics =>
        {
            topics.ToJson();

            topics.OwnsOne(t => t.Theme, theme =>
            {
                theme.Property(t => t.ButtonColor)
                    .HasMaxLength(7)
                    .IsRequired();

                theme.Property(t => t.TextColor)
                    .HasMaxLength(7)
                    .IsRequired();
            });

            topics.Navigation(t => t.Theme)
                .IsRequired();
        });
    }
}

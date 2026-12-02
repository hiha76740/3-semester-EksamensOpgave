using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Drafts;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExhibitionService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Defines the Entity Framework Core mapping for subject draft.
/// </summary>
internal sealed class SubjectDraftConfiguration : IEntityTypeConfiguration<SubjectDraft>
{
    void IEntityTypeConfiguration<SubjectDraft>.Configure(EntityTypeBuilder<SubjectDraft> builder)
    {
        builder.HasKey(sd => sd.Id);

        builder.Property(sd => sd.Id)
            .HasConversion(
                id => id.Value,
                value => new SubjectDraftId(value));

        builder.Property(sd => sd.QuizId)
            .HasConversion(
                id => id!.Value,
                value => new QuizId(value));

        builder.Property(sd => sd.QuizDraftId)
            .HasConversion(
                id => id!.Value,
                value => new QuizDraftId(value));

        builder.Property(sd => sd.Title)
            .HasMaxLength(200);

        builder.Property(sd => sd.TitleEn)
            .HasMaxLength(200);

        builder.Property(sd => sd.Description)
            .HasMaxLength(700);

        builder.Property(sd => sd.DescriptionEn)
            .HasMaxLength(700);

        builder.Property(sd => sd.IsQuiz)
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

        builder.OwnsMany(s => s.TopicDrafts, topics =>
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

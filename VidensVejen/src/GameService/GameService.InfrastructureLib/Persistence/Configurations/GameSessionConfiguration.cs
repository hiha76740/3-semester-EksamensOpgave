using GameService.DomainLib.Entities.Quizzes;
using GameService.DomainLib.Entities.Sessions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Defines the Entity Framework Core mapping for game session.
/// </summary>
internal sealed class GameSessionConfiguration : IEntityTypeConfiguration<GameSession>
{
    void IEntityTypeConfiguration<GameSession>.Configure(EntityTypeBuilder<GameSession> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
            id => id.Value,
            value => new GameSessionId(value));

        builder.Property(x => x.QuizId)
            .HasConversion(
            id => id.Value,
            value => new QuizId(value))
            .IsRequired();

        builder.HasIndex(x => x.QuizId);

        builder.OwnsMany(x => x.Answers, answers => answers.ToJson());
    }
}

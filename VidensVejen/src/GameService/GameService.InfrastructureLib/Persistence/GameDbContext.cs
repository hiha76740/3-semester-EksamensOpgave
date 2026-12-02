using GameService.DomainLib.Entities.Drafts;
using GameService.DomainLib.Entities.Quizzes;
using GameService.DomainLib.Entities.Sessions;
using Microsoft.EntityFrameworkCore;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;
using VidensVejen.BuildingBlocksLib.Messaging.Outbox;

namespace GameService.InfrastructureLib.Persistence;

/// <summary>
/// Tracks changes and maps the entities stored by GameService to the database.
/// </summary>
public class GameDbContext : DbContext
{
    /// <summary>
    /// The database set for quiz drafts.
    /// </summary>
    public DbSet<QuizDraft> QuizDrafts { get; set; }
    /// <summary>
    /// The database set for draft questions.
    /// </summary>
    public DbSet<QuestionDraft> DraftQuestions { get; set; }
    /// <summary>
    /// The database set for quizzes.
    /// </summary>
    public DbSet<Quiz> Quizzes { get; set; }
    /// <summary>
    /// The database set for questions.
    /// </summary>
    public DbSet<Question> Questions { get; set; }
    /// <summary>
    /// The database set for game sessions.
    /// </summary>
    public DbSet<GameSession> GameSessions { get; set; }
    /// <summary>
    /// The database set for outbox messages.
    /// </summary>
    public DbSet<OutboxMessage> Outbox { get; set; }
    /// <summary>
    /// The database set for inbox messages.
    /// </summary>
    public DbSet<InboxMessage> Inbox { get; set; }


    /// <summary>
    /// Initializes the game db context with its supplied dependencies.
    /// </summary>
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

    /// <summary>
    /// Configures the Entity Framework Core model for this database context.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GameDbContext).Assembly);
    }
}

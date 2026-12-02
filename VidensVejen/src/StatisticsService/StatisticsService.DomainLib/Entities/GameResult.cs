namespace StatisticsService.DomainLib.Entities;

/// <summary>
/// Represents the completed session data used to calculate quiz statistics.
/// </summary>
public class GameResult
{
    /// <summary>
    /// The unique identifier of this completed quiz result.
    /// </summary>
    public GameResultId Id { get; init; } = null!;
    /// <summary>
    /// The identifier of the associated published quiz.
    /// </summary>
    public Guid QuizId { get; init; }
    /// <summary>
    /// The quiz title associated with this completed quiz result.
    /// </summary>
    public string QuizTitle { get; init; } = string.Empty;
    /// <summary>
    /// The identifier of the associated exhibition.
    /// </summary>
    public Guid ExhibitionId { get; init; }
    /// <summary>
    /// The number of correctly answered questions.
    /// </summary>
    public int CorrectCount { get; init; }
    /// <summary>
    /// The total number of questions in the quiz.
    /// </summary>
    public int TotalCount { get; init; }
    /// <summary>
    /// The time when the quiz session was completed.
    /// </summary>
    public DateTime CompletedAt { get; init; }

    /// <summary>
    /// Creates a completed quiz result from the supplied values.
    /// </summary>
    /// <param name="sessionId">
    /// The identifier of the associated session.
    /// </param>
    /// <param name="quizId">
    /// The identifier of the associated quiz.
    /// </param>
    /// <param name="quizTitle">
    /// The quiz title used by the operation.
    /// </param>
    /// <param name="exhibitionId">
    /// The identifier of the associated exhibition.
    /// </param>
    /// <param name="correctCount">
    /// The correct count used by the operation.
    /// </param>
    /// <param name="totalCount">
    /// The total count used by the operation.
    /// </param>
    /// <param name="completedAt">
    /// The completed at used by the operation.
    /// </param>
    /// <returns>
    /// The resulting game result.
    /// </returns>
    public static GameResult Create(Guid sessionId, Guid quizId, string quizTitle, Guid exhibitionId, int correctCount, int totalCount, DateTime completedAt)
    {
        var gameResult = new GameResult(new GameResultId(sessionId), quizId, quizTitle, exhibitionId, correctCount, totalCount, completedAt);

        return gameResult;
    }

    private GameResult(GameResultId id, Guid quizId, string quizTitle, Guid exhibitionId, int correctCount, int totalCount, DateTime completedAt)
    {
        Id = id;
        QuizId = quizId;
        QuizTitle = quizTitle;
        ExhibitionId = exhibitionId;
        CorrectCount = correctCount;
        TotalCount = totalCount;
        CompletedAt = completedAt;
    }

    // EF Core constructor
    private GameResult() { }
}

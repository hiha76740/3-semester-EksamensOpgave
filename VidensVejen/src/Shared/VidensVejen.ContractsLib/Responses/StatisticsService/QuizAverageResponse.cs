namespace VidensVejen.ContractsLib.Responses.StatisticsService;

/// <summary>
/// Returns the average score and completed game count for a quiz.
/// </summary>
/// <param name="QuizId">
/// The identifier of the published quiz.
/// </param>
/// <param name="AveragePercentage">
/// The average score across completed games, as a whole percentage from 0 to 100.
/// </param>
/// <param name="GameCount">
/// The number of completed games included in the average.
/// </param>
/// <example>
/// {
///     "quizId": "123e4567-e89b-42d3-a456-426614174002",
///     "averagePercentage": 75,
///     "gameCount": 12
/// }
/// </example>
public record QuizAverageResponse(
    Guid QuizId,
    int AveragePercentage,
    int GameCount
    )
{
    /// <summary>
    /// The identifier of the published quiz.
    /// </summary>
    public Guid QuizId { get; init; } = QuizId;

    /// <summary>
    /// The average score across completed games, as a whole percentage from 0 to 100.
    /// </summary>
    public int AveragePercentage { get; init; } = AveragePercentage;

    /// <summary>
    /// The number of completed games included in the average.
    /// </summary>
    public int GameCount { get; init; } = GameCount;
}

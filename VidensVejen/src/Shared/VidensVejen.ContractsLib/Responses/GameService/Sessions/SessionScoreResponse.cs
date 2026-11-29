namespace VidensVejen.ContractsLib.Responses.GameService.Sessions;

/// <summary>
/// Returns the guest's score for a quiz session.
/// </summary>
/// <param name="CorrectCount">
/// The number of correctly answered questions.
/// </param>
/// <param name="TotalCount">
/// The number of questions in the quiz.
/// </param>
/// <param name="Percentage">
/// The session score as a whole percentage from 0 to 100.
/// </param>
/// <example>
/// {
///     "correctCount": 1,
///     "totalCount": 1,
///     "percentage": 100
/// }
/// </example>
public record SessionScoreResponse(
    int CorrectCount,
    int TotalCount,
    int Percentage
    )
{
    /// <summary>
    /// The number of correctly answered questions.
    /// </summary>
    public int CorrectCount { get; init; } = CorrectCount;

    /// <summary>
    /// The number of questions in the quiz.
    /// </summary>
    public int TotalCount { get; init; } = TotalCount;

    /// <summary>
    /// The session score as a whole percentage from 0 to 100.
    /// </summary>
    public int Percentage { get; init; } = Percentage;
}

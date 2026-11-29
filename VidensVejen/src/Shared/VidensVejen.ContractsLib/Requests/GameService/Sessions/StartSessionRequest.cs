namespace VidensVejen.ContractsLib.Requests.GameService.Sessions;

/// <summary>
/// Selects the published quiz to play in a new session.
/// </summary>
/// <param name="QuizId">
/// The identifier of the published quiz.
/// </param>
/// <example>
/// {
///     "quizId": "123e4567-e89b-42d3-a456-426614174002"
/// }
/// </example>
public record StartSessionRequest(
    Guid QuizId
    )
{
    /// <summary>
    /// The identifier of the published quiz.
    /// </summary>
    public Guid QuizId { get; init; } = QuizId;
}

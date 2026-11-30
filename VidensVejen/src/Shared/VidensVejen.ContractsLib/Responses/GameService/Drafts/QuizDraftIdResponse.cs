namespace VidensVejen.ContractsLib.Responses.GameService.Drafts;

/// <summary>
/// Identifies a quiz draft.
/// </summary>
/// <param name="QuizDraftId">
/// The identifier of the quiz draft.
/// </param>
/// <example>
/// {
///     "quizDraftId": "123e4567-e89b-42d3-a456-426614174006"
/// }
/// </example>
public record QuizDraftIdResponse(
    Guid QuizDraftId
    )
{
    /// <summary>
    /// The identifier of the quiz draft.
    /// </summary>
    public Guid QuizDraftId { get; init; } = QuizDraftId;
}

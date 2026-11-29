namespace VidensVejen.ContractsLib.Requests.GameService.Sessions;

/// <summary>
/// Submits the guest's selected answer for a question in a quiz session.
/// </summary>
/// <param name="QuestionId">
/// The identifier of the question being answered.
/// </param>
/// <param name="ChoiceIndex">
/// The zero-based index of the selected choice, as returned when the session starts.
/// </param>
/// <example>
/// {
///     "questionId": "123e4567-e89b-42d3-a456-426614174003",
///     "choiceIndex": 0
/// }
/// </example>
public record AnswerQuestionRequest(
    Guid QuestionId,
    int ChoiceIndex
    )
{
    /// <summary>
    /// The identifier of the question being answered.
    /// </summary>
    public Guid QuestionId { get; init; } = QuestionId;

    /// <summary>
    /// The zero-based index of the selected choice, as returned when the session starts.
    /// </summary>
    public int ChoiceIndex { get; init; } = ChoiceIndex;
}

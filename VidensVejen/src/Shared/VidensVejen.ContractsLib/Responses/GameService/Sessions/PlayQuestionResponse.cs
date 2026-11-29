namespace VidensVejen.ContractsLib.Responses.GameService.Sessions;

/// <summary>
/// Returns a playable question and the choices presented to the guest.
/// </summary>
/// <param name="Id">
/// The identifier of the published question.
/// </param>
/// <param name="Text">
/// The question text in Danish. This can be null.
/// </param>
/// <param name="TextEn">
/// The question text in English. This can be null.
/// </param>
/// <param name="Choices">
/// The answer choices in display order.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174003",
///     "text": "Hvad skal en tom papkasse sorteres som?",
///     "textEn": "How should an empty cardboard box be sorted?",
///     "choices": [
///         {
///             "index": 0,
///             "text": "Pap",
///             "textEn": "Cardboard"
///         },
///         {
///             "index": 1,
///             "text": "Plast",
///             "textEn": "Plastic"
///         }
///     ]
/// }
/// </example>
public record PlayQuestionResponse(
    Guid Id,
    string? Text,
    string? TextEn,
    List<PlayChoiceResponse> Choices
    )
{
    /// <summary>
    /// The identifier of the published question.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The question text in Danish. This can be null.
    /// </summary>
    public string? Text { get; init; } = Text;

    /// <summary>
    /// The question text in English. This can be null.
    /// </summary>
    public string? TextEn { get; init; } = TextEn;

    /// <summary>
    /// The answer choices in display order.
    /// </summary>
    public List<PlayChoiceResponse> Choices { get; init; } = Choices;
}

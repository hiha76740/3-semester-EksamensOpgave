namespace VidensVejen.ContractsLib.Requests.GameService.Drafts;

/// <summary>
/// Supplies the bilingual question text and choices for a draft question.
/// </summary>
/// <param name="Text">
/// The question text in Danish. This can be null.
/// </param>
/// <param name="TextEn">
/// The question text in English. This can be null.
/// </param>
/// <param name="Choices">
/// The answer choices in display order. This can be null.
/// </param>
/// <example>
/// {
///     "text": "Hvad skal en tom papkasse sorteres som?",
///     "textEn": "How should an empty cardboard box be sorted?",
///     "choices": [
///         {
///             "text": "Pap",
///             "textEn": "Cardboard",
///             "correctAnswer": true,
///             "feedback": "Rigtigt!",
///             "feedbackEn": "Correct!"
///         },
///         {
///             "text": "Plast",
///             "textEn": "Plastic",
///             "correctAnswer": false,
///             "feedback": "En papkasse skal sorteres som pap.",
///             "feedbackEn": "A cardboard box belongs with cardboard."
///         }
///     ]
/// }
/// </example>
public record UpdateQuestionDraftRequest(
    string? Text,
    string? TextEn,
    List<UpdateChoiceDraftRequest>? Choices
    )
{
    /// <summary>
    /// The question text in Danish. This can be null.
    /// </summary>
    public string? Text { get; init; } = Text;

    /// <summary>
    /// The question text in English. This can be null.
    /// </summary>
    public string? TextEn { get; init; } = TextEn;

    /// <summary>
    /// The answer choices in display order. This can be null.
    /// </summary>
    public List<UpdateChoiceDraftRequest>? Choices { get; init; } = Choices;
}

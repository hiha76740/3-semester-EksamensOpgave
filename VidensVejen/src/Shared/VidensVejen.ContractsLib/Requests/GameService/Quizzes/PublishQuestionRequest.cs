namespace VidensVejen.ContractsLib.Requests.GameService.Quizzes;

/// <summary>
/// Supplies a question and its answer choices for quiz publication.
/// </summary>
/// <param name="Text">
/// The question text in Danish.
/// </param>
/// <param name="TextEn">
/// The question text in English.
/// </param>
/// <param name="Choices">
/// The answer choices in display order. Supply at least two choices and mark exactly one as correct.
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
public record PublishQuestionRequest(
    string Text,
    string TextEn,
    List<PublishChoiceRequest> Choices
    )
{
    /// <summary>
    /// The question text in Danish.
    /// </summary>
    public string Text { get; init; } = Text;

    /// <summary>
    /// The question text in English.
    /// </summary>
    public string TextEn { get; init; } = TextEn;

    /// <summary>
    /// The answer choices in display order. Supply at least two choices and mark exactly one as correct.
    /// </summary>
    public List<PublishChoiceRequest> Choices { get; init; } = Choices;
}

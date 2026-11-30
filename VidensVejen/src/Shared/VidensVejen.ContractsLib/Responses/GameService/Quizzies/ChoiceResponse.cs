namespace VidensVejen.ContractsLib.Responses.GameService.Quizzies;

/// <summary>
/// Returns a published choice with its correctness flag and feedback for quiz administration.
/// </summary>
/// <param name="Text">
/// The answer choice text in Danish.
/// </param>
/// <param name="TextEn">
/// The answer choice text in English.
/// </param>
/// <param name="CorrectAnswer">
/// Whether this choice is the correct answer.
/// </param>
/// <param name="Feedback">
/// The feedback for the selected answer in Danish. This can be null.
/// </param>
/// <param name="FeedbackEn">
/// The feedback for the selected answer in English. This can be null.
/// </param>
/// <example>
/// {
///     "text": "Pap",
///     "textEn": "Cardboard",
///     "correctAnswer": true,
///     "feedback": "Rigtigt!",
///     "feedbackEn": "Correct!"
/// }
/// </example>
public record ChoiceResponse(
    string Text,
    string TextEn,
    bool CorrectAnswer,
    string? Feedback,
    string? FeedbackEn
    )
{
    /// <summary>
    /// The answer choice text in Danish.
    /// </summary>
    public string Text { get; init; } = Text;

    /// <summary>
    /// The answer choice text in English.
    /// </summary>
    public string TextEn { get; init; } = TextEn;

    /// <summary>
    /// Whether this choice is the correct answer.
    /// </summary>
    public bool CorrectAnswer { get; init; } = CorrectAnswer;

    /// <summary>
    /// The feedback for the selected answer in Danish. This can be null.
    /// </summary>
    public string? Feedback { get; init; } = Feedback;

    /// <summary>
    /// The feedback for the selected answer in English. This can be null.
    /// </summary>
    public string? FeedbackEn { get; init; } = FeedbackEn;
}

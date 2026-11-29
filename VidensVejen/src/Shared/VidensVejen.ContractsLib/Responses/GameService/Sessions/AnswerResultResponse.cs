namespace VidensVejen.ContractsLib.Responses.GameService.Sessions;

/// <summary>
/// Returns the outcome, feedback and correct answer after the guest submits a choice.
/// </summary>
/// <param name="IsCorrect">
/// Whether the guest selected the correct answer.
/// </param>
/// <param name="Feedback">
/// The feedback for the selected answer in Danish. This can be null.
/// </param>
/// <param name="FeedbackEn">
/// The feedback for the selected answer in English. This can be null.
/// </param>
/// <param name="CorrectAnswer">
/// The text of the correct answer in Danish.
/// </param>
/// <param name="CorrectAnswerEn">
/// The text of the correct answer in English. This can be null.
/// </param>
/// <example>
/// {
///     "isCorrect": true,
///     "feedback": "Rigtigt!",
///     "feedbackEn": "Correct!",
///     "correctAnswer": "Pap",
///     "correctAnswerEn": "Cardboard"
/// }
/// </example>
public record AnswerResultResponse(
    bool IsCorrect,
    string? Feedback,
    string? FeedbackEn,
    string CorrectAnswer,
    string? CorrectAnswerEn
    )
{
    /// <summary>
    /// Whether the guest selected the correct answer.
    /// </summary>
    public bool IsCorrect { get; init; } = IsCorrect;

    /// <summary>
    /// The feedback for the selected answer in Danish. This can be null.
    /// </summary>
    public string? Feedback { get; init; } = Feedback;

    /// <summary>
    /// The feedback for the selected answer in English. This can be null.
    /// </summary>
    public string? FeedbackEn { get; init; } = FeedbackEn;

    /// <summary>
    /// The text of the correct answer in Danish.
    /// </summary>
    public string CorrectAnswer { get; init; } = CorrectAnswer;

    /// <summary>
    /// The text of the correct answer in English. This can be null.
    /// </summary>
    public string? CorrectAnswerEn { get; init; } = CorrectAnswerEn;
}

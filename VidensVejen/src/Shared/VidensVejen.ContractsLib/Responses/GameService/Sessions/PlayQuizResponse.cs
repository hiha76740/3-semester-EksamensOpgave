namespace VidensVejen.ContractsLib.Responses.GameService.Sessions;

/// <summary>
/// Returns the quiz questions and presentation settings used during play.
/// </summary>
/// <param name="Id">
/// The identifier of the published quiz.
/// </param>
/// <param name="Title">
/// The title in Danish. This can be null.
/// </param>
/// <param name="TitleEn">
/// The title in English. This can be null.
/// </param>
/// <param name="QuizLayout">
/// The layout used to present the answer choices. This can be null.
/// </param>
/// <param name="EndMessage">
/// The message shown after the quiz is finished in Danish. This can be null.
/// </param>
/// <param name="EndMessageEn">
/// The message shown after the quiz is finished in English. This can be null.
/// </param>
/// <param name="Questions">
/// The questions in play order.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174002",
///     "title": "Affald og genbrug",
///     "titleEn": "Waste and recycling",
///     "quizLayout": "Vertikalt",
///     "endMessage": "Godt klaret!",
///     "endMessageEn": "Well done!",
///     "questions": [
///         {
///             "id": "123e4567-e89b-42d3-a456-426614174003",
///             "text": "Hvad skal en tom papkasse sorteres som?",
///             "textEn": "How should an empty cardboard box be sorted?",
///             "choices": [
///                 {
///                     "index": 0,
///                     "text": "Pap",
///                     "textEn": "Cardboard"
///                 },
///                 {
///                     "index": 1,
///                     "text": "Plast",
///                     "textEn": "Plastic"
///                 }
///             ]
///         }
///     ]
/// }
/// </example>
public record PlayQuizResponse(
    Guid Id,
    string? Title,
    string? TitleEn,
    string? QuizLayout,
    string? EndMessage,
    string? EndMessageEn,
    List<PlayQuestionResponse> Questions
    )
{
    /// <summary>
    /// The identifier of the published quiz.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The title in Danish. This can be null.
    /// </summary>
    public string? Title { get; init; } = Title;

    /// <summary>
    /// The title in English. This can be null.
    /// </summary>
    public string? TitleEn { get; init; } = TitleEn;

    /// <summary>
    /// The layout used to present the answer choices. This can be null.
    /// </summary>
    public string? QuizLayout { get; init; } = QuizLayout;

    /// <summary>
    /// The message shown after the quiz is finished in Danish. This can be null.
    /// </summary>
    public string? EndMessage { get; init; } = EndMessage;

    /// <summary>
    /// The message shown after the quiz is finished in English. This can be null.
    /// </summary>
    public string? EndMessageEn { get; init; } = EndMessageEn;

    /// <summary>
    /// The questions in play order.
    /// </summary>
    public List<PlayQuestionResponse> Questions { get; init; } = Questions;
}

namespace VidensVejen.ContractsLib.Requests.GameService.Quizzes;

/// <summary>
/// Supplies the quiz content and draft version for publication.
/// </summary>
/// <param name="DraftId">
/// The identifier of the quiz draft to publish.
/// </param>
/// <param name="Title">
/// The title in Danish.
/// </param>
/// <param name="TitleEn">
/// The title in English.
/// </param>
/// <param name="ExhibitionId">
/// The identifier of the exhibition associated with the quiz.
/// </param>
/// <param name="QuizLayout">
/// The layout used to present the answer choices.
/// </param>
/// <param name="Questions">
/// The questions in play order.
/// </param>
/// <param name="EndMessage">
/// The message shown after the quiz is finished in Danish. This can be null.
/// </param>
/// <param name="EndMessageEn">
/// The message shown after the quiz is finished in English. This can be null.
/// </param>
/// <param name="Instruction">
/// The instructions shown before playing the quiz in Danish.
/// </param>
/// <param name="InstructionEn">
/// The instructions shown before playing the quiz in English.
/// </param>
/// <param name="DraftRowVersion">
/// The version of the quiz draft returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "draftId": "123e4567-e89b-42d3-a456-426614174006",
///     "title": "Affald og genbrug",
///     "titleEn": "Waste and recycling",
///     "exhibitionId": "123e4567-e89b-42d3-a456-426614174001",
///     "quizLayout": "Vertikalt",
///     "questions": [
///         {
///             "text": "Hvad skal en tom papkasse sorteres som?",
///             "textEn": "How should an empty cardboard box be sorted?",
///             "choices": [
///                 {
///                     "text": "Pap",
///                     "textEn": "Cardboard",
///                     "correctAnswer": true,
///                     "feedback": "Rigtigt!",
///                     "feedbackEn": "Correct!"
///                 },
///                 {
///                     "text": "Plast",
///                     "textEn": "Plastic",
///                     "correctAnswer": false,
///                     "feedback": "En papkasse skal sorteres som pap.",
///                     "feedbackEn": "A cardboard box belongs with cardboard."
///                 }
///             ]
///         }
///     ],
///     "endMessage": "Godt klaret!",
///     "endMessageEn": "Well done!",
///     "instruction": "Vælg det rigtige svar.",
///     "instructionEn": "Choose the correct answer.",
///     "draftRowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record PublishQuizRequest(
    Guid DraftId,
    string Title,
    string TitleEn,
    Guid ExhibitionId,
    string QuizLayout,
    List<PublishQuestionRequest> Questions,
    string? EndMessage,
    string? EndMessageEn,
    string Instruction,
    string InstructionEn,
    byte[] DraftRowVersion
    )
{
    /// <summary>
    /// The identifier of the quiz draft to publish.
    /// </summary>
    public Guid DraftId { get; init; } = DraftId;

    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string Title { get; init; } = Title;

    /// <summary>
    /// The title in English.
    /// </summary>
    public string TitleEn { get; init; } = TitleEn;

    /// <summary>
    /// The identifier of the exhibition associated with the quiz.
    /// </summary>
    public Guid ExhibitionId { get; init; } = ExhibitionId;

    /// <summary>
    /// The layout used to present the answer choices.
    /// </summary>
    public string QuizLayout { get; init; } = QuizLayout;

    /// <summary>
    /// The questions in play order.
    /// </summary>
    public List<PublishQuestionRequest> Questions { get; init; } = Questions;

    /// <summary>
    /// The message shown after the quiz is finished in Danish. This can be null.
    /// </summary>
    public string? EndMessage { get; init; } = EndMessage;

    /// <summary>
    /// The message shown after the quiz is finished in English. This can be null.
    /// </summary>
    public string? EndMessageEn { get; init; } = EndMessageEn;

    /// <summary>
    /// The instructions shown before playing the quiz in Danish.
    /// </summary>
    public string Instruction { get; init; } = Instruction;

    /// <summary>
    /// The instructions shown before playing the quiz in English.
    /// </summary>
    public string InstructionEn { get; init; } = InstructionEn;

    /// <summary>
    /// The version of the quiz draft returned by the API, used for optimistic concurrency. JSON uses Base64.
    /// </summary>
    public byte[] DraftRowVersion { get; init; } = DraftRowVersion;
}

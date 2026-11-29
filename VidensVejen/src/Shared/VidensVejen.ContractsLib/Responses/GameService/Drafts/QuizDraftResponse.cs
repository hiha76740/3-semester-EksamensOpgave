namespace VidensVejen.ContractsLib.Responses.GameService.Drafts;

/// <summary>
/// Returns a quiz draft with its questions, presentation settings and version.
/// </summary>
/// <param name="Id">
/// The identifier of the quiz draft.
/// </param>
/// <param name="Title">
/// The title in Danish. This can be null.
/// </param>
/// <param name="TitleEn">
/// The title in English. This can be null.
/// </param>
/// <param name="ExhibitionId">
/// The identifier of the exhibition associated with the quiz. This can be null.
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
/// <param name="Instruction">
/// The instructions shown before playing the quiz in Danish. This can be null.
/// </param>
/// <param name="InstructionEn">
/// The instructions shown before playing the quiz in English. This can be null.
/// </param>
/// <param name="RowVersion">
/// The current version of the quiz draft, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174006",
///     "title": "Affald og genbrug",
///     "titleEn": "Waste and recycling",
///     "exhibitionId": "123e4567-e89b-42d3-a456-426614174001",
///     "quizLayout": "Vertikalt",
///     "endMessage": "Godt klaret!",
///     "endMessageEn": "Well done!",
///     "questions": [
///         {
///             "id": "123e4567-e89b-42d3-a456-426614174010",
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
///     "instruction": "Vælg det rigtige svar.",
///     "instructionEn": "Choose the correct answer.",
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record QuizDraftResponse(
    Guid Id,
    string? Title,
    string? TitleEn,
    Guid? ExhibitionId,
    string? QuizLayout,
    string? EndMessage,
    string? EndMessageEn,
    List<QuestionDraftResponse> Questions,
    string? Instruction,
    string? InstructionEn,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The identifier of the quiz draft.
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
    /// The identifier of the exhibition associated with the quiz. This can be null.
    /// </summary>
    public Guid? ExhibitionId { get; init; } = ExhibitionId;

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
    public List<QuestionDraftResponse> Questions { get; init; } = Questions;

    /// <summary>
    /// The instructions shown before playing the quiz in Danish. This can be null.
    /// </summary>
    public string? Instruction { get; init; } = Instruction;

    /// <summary>
    /// The instructions shown before playing the quiz in English. This can be null.
    /// </summary>
    public string? InstructionEn { get; init; } = InstructionEn;

    /// <summary>
    /// The current version of the quiz draft, returned as Base64 in JSON for subsequent operations that check concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

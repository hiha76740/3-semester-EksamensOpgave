namespace VidensVejen.ContractsLib.Responses.GameService.Quizzies;

/// <summary>
/// Returns a published quiz with its questions, answer details and version for quiz administration.
/// </summary>
/// <param name="Id">
/// The identifier of the published quiz.
/// </param>
/// <param name="Title">
/// The title in Danish.
/// </param>
/// <param name="TitleEn">
/// The title in English. This can be null.
/// </param>
/// <param name="ExhibitionId">
/// The identifier of the exhibition associated with the quiz.
/// </param>
/// <param name="QuizLayout">
/// The layout used to present the answer choices.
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
/// The instructions shown before playing the quiz in Danish.
/// </param>
/// <param name="InstructionEn">
/// The instructions shown before playing the quiz in English.
/// </param>
/// <param name="RowVersion">
/// The current version of the published quiz, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174002",
///     "title": "Affald og genbrug",
///     "titleEn": "Waste and recycling",
///     "exhibitionId": "123e4567-e89b-42d3-a456-426614174001",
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
public record QuizResponse(
    Guid Id,
    string Title,
    string? TitleEn,
    Guid ExhibitionId,
    string QuizLayout,
    string? EndMessage,
    string? EndMessageEn,
    List<QuestionResponse> Questions,
    string Instruction,
    string InstructionEn,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The identifier of the published quiz.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string Title { get; init; } = Title;

    /// <summary>
    /// The title in English. This can be null.
    /// </summary>
    public string? TitleEn { get; init; } = TitleEn;

    /// <summary>
    /// The identifier of the exhibition associated with the quiz.
    /// </summary>
    public Guid ExhibitionId { get; init; } = ExhibitionId;

    /// <summary>
    /// The layout used to present the answer choices.
    /// </summary>
    public string QuizLayout { get; init; } = QuizLayout;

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
    public List<QuestionResponse> Questions { get; init; } = Questions;

    /// <summary>
    /// The instructions shown before playing the quiz in Danish.
    /// </summary>
    public string Instruction { get; init; } = Instruction;

    /// <summary>
    /// The instructions shown before playing the quiz in English.
    /// </summary>
    public string InstructionEn { get; init; } = InstructionEn;

    /// <summary>
    /// The current version of the published quiz, returned as Base64 in JSON for subsequent operations that check concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

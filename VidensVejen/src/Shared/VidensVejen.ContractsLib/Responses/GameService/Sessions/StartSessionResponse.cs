namespace VidensVejen.ContractsLib.Responses.GameService.Sessions;

/// <summary>
/// Returns the new session identifier and the playable quiz.
/// </summary>
/// <param name="SessionId">
/// The identifier of the newly created quiz session.
/// </param>
/// <param name="Quiz">
/// The playable quiz content for this session.
/// </param>
/// <example>
/// {
///     "sessionId": "123e4567-e89b-42d3-a456-426614174005",
///     "quiz": {
///         "id": "123e4567-e89b-42d3-a456-426614174002",
///         "title": "Affald og genbrug",
///         "titleEn": "Waste and recycling",
///         "quizLayout": "Vertikalt",
///         "endMessage": "Godt klaret!",
///         "endMessageEn": "Well done!",
///         "questions": [
///             {
///                 "id": "123e4567-e89b-42d3-a456-426614174003",
///                 "text": "Hvad skal en tom papkasse sorteres som?",
///                 "textEn": "How should an empty cardboard box be sorted?",
///                 "choices": [
///                     {
///                         "index": 0,
///                         "text": "Pap",
///                         "textEn": "Cardboard"
///                     },
///                     {
///                         "index": 1,
///                         "text": "Plast",
///                         "textEn": "Plastic"
///                     }
///                 ]
///             }
///         ]
///     }
/// }
/// </example>
public record StartSessionResponse(
    Guid SessionId,
    PlayQuizResponse Quiz
    )
{
    /// <summary>
    /// The identifier of the newly created quiz session.
    /// </summary>
    public Guid SessionId { get; init; } = SessionId;

    /// <summary>
    /// The playable quiz content for this session.
    /// </summary>
    public PlayQuizResponse Quiz { get; init; } = Quiz;
}

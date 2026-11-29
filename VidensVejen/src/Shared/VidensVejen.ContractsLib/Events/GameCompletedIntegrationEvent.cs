namespace VidensVejen.ContractsLib.Events;

/// <summary>
/// Informs StatisticsService that a quiz session has finished and provides the final score.
/// </summary>
/// <param name="EventId">
/// The unique identifier of the event, used to recognize duplicate deliveries.
/// </param>
/// <param name="EventTopic">
/// The topic used to publish this event. Its value is game-completed.
/// </param>
/// <param name="SessionId">
/// The identifier of the completed quiz session.
/// </param>
/// <param name="QuizId">
/// The identifier of the quiz that was played.
/// </param>
/// <param name="QuizTitle">
/// The quiz title at completion time, retained for historical statistics.
/// </param>
/// <param name="ExhibitionId">
/// The identifier of the exhibition associated with the quiz.
/// </param>
/// <param name="CorrectCount">
/// The number of questions answered correctly.
/// </param>
/// <param name="TotalCount">
/// The total number of questions in the quiz.
/// </param>
/// <param name="CompletedAt">
/// The UTC timestamp when the quiz session finished.
/// </param>
/// <example>
/// {
///     "EventId": "123e4567-e89b-42d3-a456-426614174101",
///     "EventTopic": "game-completed",
///     "SessionId": "123e4567-e89b-42d3-a456-426614174005",
///     "QuizId": "123e4567-e89b-42d3-a456-426614174002",
///     "QuizTitle": "Affald og genbrug",
///     "ExhibitionId": "123e4567-e89b-42d3-a456-426614174001",
///     "CorrectCount": 5,
///     "TotalCount": 8,
///     "CompletedAt": "2026-11-25T12:00:00Z"
/// }
/// </example>
public record GameCompletedIntegrationEvent(
    Guid EventId,
    string EventTopic,
    Guid SessionId,
    Guid QuizId,
    string QuizTitle,
    Guid ExhibitionId,
    int CorrectCount,
    int TotalCount,
    DateTime CompletedAt
    )
{
    /// <summary>
    /// The unique identifier of the event, used to recognize duplicate deliveries.
    /// </summary>
    public Guid EventId { get; init; } = EventId;

    /// <summary>
    /// The topic used to publish this event. Its value is game-completed.
    /// </summary>
    public string EventTopic { get; init; } = EventTopic;

    /// <summary>
    /// The identifier of the completed quiz session.
    /// </summary>
    public Guid SessionId { get; init; } = SessionId;

    /// <summary>
    /// The identifier of the quiz that was played.
    /// </summary>
    public Guid QuizId { get; init; } = QuizId;

    /// <summary>
    /// The quiz title at completion time, retained for historical statistics.
    /// </summary>
    public string QuizTitle { get; init; } = QuizTitle;

    /// <summary>
    /// The identifier of the exhibition associated with the quiz.
    /// </summary>
    public Guid ExhibitionId { get; init; } = ExhibitionId;

    /// <summary>
    /// The number of questions answered correctly.
    /// </summary>
    public int CorrectCount { get; init; } = CorrectCount;

    /// <summary>
    /// The total number of questions in the quiz.
    /// </summary>
    public int TotalCount { get; init; } = TotalCount;

    /// <summary>
    /// The UTC timestamp when the quiz session finished.
    /// </summary>
    public DateTime CompletedAt { get; init; } = CompletedAt;
}

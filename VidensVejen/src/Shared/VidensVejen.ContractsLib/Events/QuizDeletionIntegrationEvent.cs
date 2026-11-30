namespace VidensVejen.ContractsLib.Events;

/// <summary>
/// Requests deletion of the quizzes associated with a deleted exhibition.
/// </summary>
/// <param name="EventId">
/// The unique identifier of the event, used to recognize duplicate deliveries.
/// </param>
/// <param name="EventTopic">
/// The topic used to publish this event. Its value is quiz-deletion.
/// </param>
/// <param name="ExhibitionId">
/// The identifier of the deleted exhibition whose quizzes must be removed.
/// </param>
/// <example>
/// {
///     "EventId": "123e4567-e89b-42d3-a456-426614174102",
///     "EventTopic": "quiz-deletion",
///     "ExhibitionId": "123e4567-e89b-42d3-a456-426614174001"
/// }
/// </example>
public record QuizDeletionIntegrationEvent(
    Guid EventId,
    string EventTopic,
    Guid ExhibitionId
    )
{
    /// <summary>
    /// The unique identifier of the event, used to recognize duplicate deliveries.
    /// </summary>
    public Guid EventId { get; init; } = EventId;

    /// <summary>
    /// The topic used to publish this event. Its value is quiz-deletion.
    /// </summary>
    public string EventTopic { get; init; } = EventTopic;

    /// <summary>
    /// The identifier of the deleted exhibition whose quizzes must be removed.
    /// </summary>
    public Guid ExhibitionId { get; init; } = ExhibitionId;
}

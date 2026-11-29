namespace VidensVejen.ContractsLib.Events;

/// <summary>
/// Informs UserService that the sign-in account was deleted so it can remove the corresponding user profile.
/// </summary>
/// <param name="EventId">
/// The unique identifier of the event, used to recognize duplicate deliveries.
/// </param>
/// <param name="EventTopic">
/// The topic used to publish this event. Its value is user-deletion.
/// </param>
/// <param name="UserId">
/// The identifier shared by the sign-in account and user profile.
/// </param>
/// <example>
/// {
///     "EventId": "123e4567-e89b-42d3-a456-426614174104",
///     "EventTopic": "user-deletion",
///     "UserId": "123e4567-e89b-42d3-a456-426614174012"
/// }
/// </example>
public record UserDeletionIntegrationEvent(
    Guid EventId,
    string EventTopic,
    Guid UserId
    )
{
    /// <summary>
    /// The unique identifier of the event, used to recognize duplicate deliveries.
    /// </summary>
    public Guid EventId { get; init; } = EventId;

    /// <summary>
    /// The topic used to publish this event. Its value is user-deletion.
    /// </summary>
    public string EventTopic { get; init; } = EventTopic;

    /// <summary>
    /// The identifier shared by the sign-in account and user profile.
    /// </summary>
    public Guid UserId { get; init; } = UserId;
}

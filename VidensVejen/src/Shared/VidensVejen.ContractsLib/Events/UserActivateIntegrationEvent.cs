namespace VidensVejen.ContractsLib.Events;

/// <summary>
/// Informs AuthService that the user profile has been created or its email address has been updated, so the account can be activated.
/// </summary>
/// <param name="EventId">
/// The unique identifier of the event, used to recognize duplicate deliveries.
/// </param>
/// <param name="EventTopic">
/// The topic used to publish this event. Its value is user-activate.
/// </param>
/// <param name="UserId">
/// The identifier shared by the sign-in account and user profile.
/// </param>
/// <example>
/// {
///     "EventId": "123e4567-e89b-42d3-a456-426614174103",
///     "EventTopic": "user-activate",
///     "UserId": "123e4567-e89b-42d3-a456-426614174012"
/// }
/// </example>
public record UserActivateIntegrationEvent(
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
    /// The topic used to publish this event. Its value is user-activate.
    /// </summary>
    public string EventTopic { get; init; } = EventTopic;

    /// <summary>
    /// The identifier shared by the sign-in account and user profile.
    /// </summary>
    public Guid UserId { get; init; } = UserId;
}

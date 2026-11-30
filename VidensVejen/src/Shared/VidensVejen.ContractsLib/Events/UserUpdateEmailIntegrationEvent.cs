namespace VidensVejen.ContractsLib.Events;

/// <summary>
/// Informs UserService of a sign-in email change so it can update the corresponding user profile.
/// </summary>
/// <param name="EventId">
/// The unique identifier of the event, used to recognize duplicate deliveries.
/// </param>
/// <param name="EventTopic">
/// The topic used to publish this event. Its value is user-update-email.
/// </param>
/// <param name="UserId">
/// The identifier shared by the sign-in account and user profile.
/// </param>
/// <param name="Email">
/// The email address to store on the user profile.
/// </param>
/// <example>
/// {
///     "EventId": "123e4567-e89b-42d3-a456-426614174106",
///     "EventTopic": "user-update-email",
///     "UserId": "123e4567-e89b-42d3-a456-426614174012",
///     "Email": "sue.storm@example.com"
/// }
/// </example>
public record UserUpdateEmailIntegrationEvent(
    Guid EventId,
    string EventTopic,
    Guid UserId,
    string Email
    )
{
    /// <summary>
    /// The unique identifier of the event, used to recognize duplicate deliveries.
    /// </summary>
    public Guid EventId { get; init; } = EventId;

    /// <summary>
    /// The topic used to publish this event. Its value is user-update-email.
    /// </summary>
    public string EventTopic { get; init; } = EventTopic;

    /// <summary>
    /// The identifier shared by the sign-in account and user profile.
    /// </summary>
    public Guid UserId { get; init; } = UserId;

    /// <summary>
    /// The email address to store on the user profile.
    /// </summary>
    public string Email { get; init; } = Email;
}

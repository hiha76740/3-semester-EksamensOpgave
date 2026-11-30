namespace VidensVejen.ContractsLib.Events;

/// <summary>
/// Informs UserService of a new registration and provides the details needed to create the user profile.
/// </summary>
/// <param name="EventId">
/// The unique identifier of the event, used to recognize duplicate deliveries.
/// </param>
/// <param name="EventTopic">
/// The topic used to publish this event. Its value is user-registered.
/// </param>
/// <param name="UserId">
/// The identifier shared by the sign-in account and user profile.
/// </param>
/// <param name="Firstname">
/// The user's first name.
/// </param>
/// <param name="Surname">
/// The user's surname.
/// </param>
/// <param name="Email">
/// The email address to store on the user profile.
/// </param>
/// <example>
/// {
///     "EventId": "123e4567-e89b-42d3-a456-426614174105",
///     "EventTopic": "user-registered",
///     "UserId": "123e4567-e89b-42d3-a456-426614174012",
///     "Firstname": "Sue",
///     "Surname": "Storm",
///     "Email": "sue.storm@example.com"
/// }
/// </example>
public record UserRegisteredIntegrationEvent(
    Guid EventId,
    string EventTopic,
    Guid UserId,
    string Firstname,
    string Surname,
    string Email
    )
{
    /// <summary>
    /// The unique identifier of the event, used to recognize duplicate deliveries.
    /// </summary>
    public Guid EventId { get; init; } = EventId;

    /// <summary>
    /// The identifier shared by the sign-in account and user profile.
    /// </summary>
    public Guid UserId { get; init; } = UserId;

    /// <summary>
    /// The topic used to publish this event. Its value is user-registered.
    /// </summary>
    public string EventTopic { get; init; } = EventTopic;

    /// <summary>
    /// The user's first name.
    /// </summary>
    public string Firstname { get; init; } = Firstname;

    /// <summary>
    /// The user's surname.
    /// </summary>
    public string Surname { get; init; } = Surname;

    /// <summary>
    /// The email address to store on the user profile.
    /// </summary>
    public string Email { get; init; } = Email;
}

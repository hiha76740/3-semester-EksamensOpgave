namespace VidensVejen.ContractsLib.Responses.UserService;

/// <summary>
/// Returns the profile details and version stored by UserService.
/// </summary>
/// <param name="Id">
/// The identifier of the user profile.
/// </param>
/// <param name="Firstname">
/// The user's first name.
/// </param>
/// <param name="Surname">
/// The user's surname.
/// </param>
/// <param name="Email">
/// The email address.
/// </param>
/// <param name="RowVersion">
/// The current version of the user profile, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174012",
///     "firstname": "Sue",
///     "surname": "Storm",
///     "email": "sue.storm@example.com",
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record UserResponse(
    Guid Id,
    string Firstname,
    string Surname,
    string Email,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The identifier of the user profile.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The user's first name.
    /// </summary>
    public string Firstname { get; init; } = Firstname;

    /// <summary>
    /// The user's surname.
    /// </summary>
    public string Surname { get; init; } = Surname;

    /// <summary>
    /// The email address.
    /// </summary>
    public string Email { get; init; } = Email;

    /// <summary>
    /// The current version of the user profile, returned as Base64 in JSON for subsequent operations that check concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

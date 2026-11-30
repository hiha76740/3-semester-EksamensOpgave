namespace VidensVejen.ContractsLib.Requests.AuthService;

/// <summary>
/// Supplies profile details, credentials and initial permissions for a new user.
/// </summary>
/// <param name="Firstname">
/// The user's first name.
/// </param>
/// <param name="Surname">
/// The user's surname.
/// </param>
/// <param name="Email">
/// The email address.
/// </param>
/// <param name="Password">
/// The new password for the account.
/// </param>
/// <param name="PermissionsIds">
/// The IDs of the permissions to assign to the account.
/// </param>
/// <example>
/// {
///     "firstname": "Sue",
///     "surname": "Storm",
///     "email": "sue.storm@example.com",
///     "password": "ExamplePassword2026!",
///     "permissionsIds": [
///         "123e4567-e89b-42d3-a456-426614174011"
///     ],
///     "permissionIds": [
///         "123e4567-e89b-42d3-a456-426614174011"
///     ]
/// }
/// </example>
public record RegisterUserRequest(
    string Firstname,
    string Surname,
    string Email,
    string Password,
    List<Guid> PermissionsIds
    )
{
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
    /// The new password for the account.
    /// </summary>
    public string Password { get; init; } = Password;

    /// <summary>
    /// The IDs of the permissions to assign to the account.
    /// </summary>
    public List<Guid> PermissionIds { get; init; } = PermissionsIds;
}

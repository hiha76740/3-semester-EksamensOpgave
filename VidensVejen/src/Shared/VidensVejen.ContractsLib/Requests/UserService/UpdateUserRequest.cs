namespace VidensVejen.ContractsLib.Requests.UserService;

/// <summary>
/// Supplies the updated profile name and expected profile version.
/// </summary>
/// <param name="Firstname">
/// The user's first name.
/// </param>
/// <param name="Surname">
/// The user's surname.
/// </param>
/// <param name="RowVersion">
/// The version of the user profile returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "firstname": "Sue",
///     "surname": "Storm",
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record UpdateUserRequest(
    string Firstname,
    string Surname,
    byte[] RowVersion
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
    /// The version of the user profile returned by the API, used for optimistic concurrency. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

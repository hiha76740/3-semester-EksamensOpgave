namespace VidensVejen.ContractsLib.Responses.AuthService;

/// <summary>
/// Returns the sign-in account, assigned permissions and account version.
/// </summary>
/// <param name="Id">
/// The identifier of the sign-in account.
/// </param>
/// <param name="Email">
/// The email address.
/// </param>
/// <param name="Permissions">
/// The permissions assigned to the sign-in account.
/// </param>
/// <param name="RowVersion">
/// The current version of the sign-in account, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174012",
///     "email": "sue.storm@example.com",
///     "permissions": [
///         {
///             "id": "123e4567-e89b-42d3-a456-426614174011",
///             "name": "User.Read"
///         }
///     ],
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record AuthUserResponse(
    Guid Id,
    string Email,
    IReadOnlyList<PermissionResponse> Permissions,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The identifier of the sign-in account.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The email address.
    /// </summary>
    public string Email { get; init; } = Email;

    /// <summary>
    /// The permissions assigned to the sign-in account.
    /// </summary>
    public IReadOnlyList<PermissionResponse> Permissions { get; init; } = Permissions;


    /// <summary>
    /// The current version of the sign-in account, returned as Base64 in JSON for subsequent operations that check concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;

}

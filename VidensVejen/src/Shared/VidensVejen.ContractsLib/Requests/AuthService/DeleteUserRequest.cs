namespace VidensVejen.ContractsLib.Requests.AuthService;

/// <summary>
/// Supplies the expected account version when deleting a user.
/// </summary>
/// <param name="RowVersion">
/// The version of the sign-in account returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record DeleteUserRequest(byte[] RowVersion)
{
    /// <summary>
    /// The row version returned when the user was last retrieved.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

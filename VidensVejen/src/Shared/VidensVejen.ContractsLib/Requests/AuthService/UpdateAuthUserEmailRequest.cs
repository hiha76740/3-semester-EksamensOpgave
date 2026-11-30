namespace VidensVejen.ContractsLib.Requests.AuthService;

/// <summary>
/// Supplies the new sign-in email and the expected account version.
/// </summary>
/// <param name="Email">
/// The email address.
/// </param>
/// <param name="RowVersion">
/// The version of the sign-in account returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "email": "sue.storm@example.com",
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record UpdateAuthUserEmailRequest(string Email, byte[] RowVersion)
{
    /// <summary>
    /// The email address.
    /// </summary>
    public string Email { get; init; } = Email;

    /// <summary>
    /// The version of the sign-in account returned by the API, used for optimistic concurrency. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

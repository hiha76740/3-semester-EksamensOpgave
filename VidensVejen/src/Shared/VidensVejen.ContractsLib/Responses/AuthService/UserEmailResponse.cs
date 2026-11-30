namespace VidensVejen.ContractsLib.Responses.AuthService;

/// <summary>
/// Returns the sign-in email and its account version.
/// </summary>
/// <param name="Email">
/// The email address.
/// </param>
/// <param name="RowVersion">
/// The current version of the sign-in account, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <example>
/// {
///     "email": "sue.storm@example.com",
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record UserEmailResponse(string Email, byte[] RowVersion)
{
    /// <summary>
    /// The email address.
    /// </summary>
    public string Email { get; init; } = Email;

    /// <summary>
    /// The current version of the sign-in account, returned as Base64 in JSON for subsequent operations that check concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

namespace VidensVejen.ContractsLib.Requests.AuthService;

/// <summary>
/// Requests an administrative password reset for the selected user.
/// </summary>
/// <param name="Password">
/// The new password for the account.
/// </param>
/// <param name="RowVersion">
/// The version of the sign-in account returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "password": "ExamplePassword2026!",
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record ResetUserPasswordRequest(
    string Password,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The new password for the account.
    /// </summary>
    public string Password { get; set; } = Password;


    /// <summary>
    /// The version of the sign-in account returned by the API, used for optimistic concurrency. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

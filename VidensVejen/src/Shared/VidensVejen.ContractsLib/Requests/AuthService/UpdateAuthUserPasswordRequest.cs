namespace VidensVejen.ContractsLib.Requests.AuthService;


/// <summary>
/// Supplies the current and new passwords for a password change.
/// </summary>
/// <param name="Password">
/// The new password for the account.
/// </param>
/// <param name="OldPassword">
/// The current password for the account.
/// </param>
/// <param name="RowVersion">
/// The version of the sign-in account returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "password": "ExamplePassword2026!",
///     "oldPassword": "PreviousExample2026!",
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record UpdateAuthUserPasswordRequest(string Password, string OldPassword, byte[] RowVersion)
{
    /// <summary>
    /// The new password for the account.
    /// </summary>
    public string Password { get; init; } = Password;

    /// <summary>
    /// The current password for the account.
    /// </summary>
    public string OldPassword { get; init; } = OldPassword;

    /// <summary>
    /// The version of the sign-in account returned by the API, used for optimistic concurrency. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
};

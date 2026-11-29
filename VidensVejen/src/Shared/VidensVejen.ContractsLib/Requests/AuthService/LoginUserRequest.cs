namespace VidensVejen.ContractsLib.Requests.AuthService;

/// <summary>
/// Supplies credentials for signing in.
/// </summary>
/// <param name="Email">
/// The email address.
/// </param>
/// <param name="Password">
/// The password used to sign in.
/// </param>
/// <example>
/// {
///     "email": "sue.storm@example.com",
///     "password": "ExamplePassword2026!"
/// }
/// </example>
public record LoginUserRequest(
    string Email,
    string Password
    )
{
    /// <summary>
    /// The email address.
    /// </summary>
    public string Email { get; init; } = Email;

    /// <summary>
    /// The password used to sign in.
    /// </summary>
    public string Password { get; init; } = Password;
}

namespace VidensVejen.ContractsLib.Requests.AuthService;

/// <summary>
/// Carries the token values read from the authentication cookies for a refresh.
/// </summary>
/// <param name="AccessToken">
/// The access token used to identify the account during refresh. It may have expired.
/// </param>
/// <param name="RefreshToken">
/// The refresh token used to authorize token renewal.
/// </param>
/// <example>
/// {
///     "accessToken": "example-expired-access-token",
///     "refreshToken": "example-refresh-token"
/// }
/// </example>
public record RefreshTokenRequest(
    string AccessToken,
    string RefreshToken
    )
{
    /// <summary>
    /// The access token used to identify the account during refresh. It may have expired.
    /// </summary>
    public string AccessToken { get; init; } = AccessToken;

    /// <summary>
    /// The refresh token used to authorize token renewal.
    /// </summary>
    public string RefreshToken { get; init; } = RefreshToken;
}

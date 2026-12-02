namespace VidensVejen.Web.ServicesInterfaces;

/// <summary>
/// Defines operations for sign-in, sign-out and session renewal.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Signs in with the supplied credentials.
    /// </summary>
    /// <param name="username">
    /// The username used by the operation.
    /// </param>
    /// <param name="password">
    /// The password used by the operation.
    /// </param>
    /// <returns>
    /// The result of the operation.
    /// </returns>
    Task<int> Login(string username, string password);

    /// <summary>
    /// Ends the current authenticated session.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task LogOut();

    /// <summary>
    /// Renews the authentication cookies through AuthService.
    /// </summary>
    Task RefreshAsync();
}

namespace AuthService.ApplicationLib.Authentication;

/// <summary>
/// Defines operations for password hashing and verification.
/// </summary>
public interface IPasswordHashService
{
    /// <summary>
    /// Produces a stored password hash from the supplied password.
    /// </summary>
    /// <param name="password">
    /// The password used by the operation.
    /// </param>
    /// <returns>
    /// The result of the operation.
    /// </returns>
    string Hash(string password);
    /// <summary>
    /// Checks the supplied password against the stored hash.
    /// </summary>
    /// <param name="password">
    /// The password used by the operation.
    /// </param>
    /// <param name="passwordHash">
    /// The stored hash of the account password.
    /// </param>
    /// <returns>
    /// True when the check succeeds; otherwise, false.
    /// </returns>
    bool Verify(string password, string passwordHash);
}

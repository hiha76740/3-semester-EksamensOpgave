namespace AuthService.ApplicationLib.Authentication;

/// <summary>
/// Defines operations for generating refresh tokens.
/// </summary>
public interface IRefreshTokenService
{
    /// <summary>
    /// Generates a random token for session renewal.
    /// </summary>
    /// <returns>
    /// The result of the operation.
    /// </returns>
    string GenerateRefreshToken();
}

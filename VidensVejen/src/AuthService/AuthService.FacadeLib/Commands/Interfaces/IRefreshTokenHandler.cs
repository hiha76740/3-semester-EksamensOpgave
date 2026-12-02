using AuthService.FacadeLib.Commands.DTOs;

namespace AuthService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Renews authentication using the supplied access and refresh tokens.
/// </summary>
public interface IRefreshTokenHandler
{
    /// <summary>
    /// Renews authentication using the supplied access and refresh tokens.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// The resulting token, or null if no result is available.
    /// </returns>
    Task<TokenDto?> HandleAsync(RefreshTokenCommand command);
}

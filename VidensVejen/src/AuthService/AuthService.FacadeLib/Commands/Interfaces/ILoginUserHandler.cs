using AuthService.FacadeLib.Commands.DTOs;

namespace AuthService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Validates the supplied credentials and creates authentication tokens.
/// </summary>
public interface ILoginUserHandler
{
    /// <summary>
    /// Validates the supplied credentials and creates authentication tokens.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// The resulting token, or null if no result is available.
    /// </returns>
    Task<TokenDto?> HandleAsync(LoginUserCommand command);
}

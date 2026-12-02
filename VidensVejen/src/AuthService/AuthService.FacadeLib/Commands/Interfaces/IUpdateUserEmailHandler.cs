using AuthService.FacadeLib.Commands.DTOs;
using AuthService.FacadeLib.Queries.DTOs;

namespace AuthService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Updates the email address for the user.
/// </summary>
public interface IUpdateUserEmailHandler
{
    /// <summary>
    /// Updates the email address for the user.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// The resulting auth user email.
    /// </returns>
    Task<AuthUserEmailDto> HandleAsync(UpdateAuthUserEmailCommand command);
}

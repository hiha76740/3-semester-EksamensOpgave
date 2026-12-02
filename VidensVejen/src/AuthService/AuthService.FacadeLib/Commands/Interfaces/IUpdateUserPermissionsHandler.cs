using AuthService.FacadeLib.Commands.DTOs;
using AuthService.FacadeLib.Queries.DTOs;

namespace AuthService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Replaces the permissions assigned to the sign-in account.
/// </summary>
public interface IUpdateUserPermissionsHandler
{
    /// <summary>
    /// Replaces the permissions assigned to the sign-in account.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// The resulting auth user.
    /// </returns>
    Task<AuthUserDto> HandleAsync(UpdateAuthUserPermissionsCommand command);
}

using UserService.FacadeLib.Commands.DTOs;
using UserService.FacadeLib.Queries.DTOs;

namespace UserService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Updates the user profile.
/// </summary>
public interface IUpdateUserHandler
{
    /// <summary>
    /// Updates the user profile.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// The resulting user.
    /// </returns>
    Task<UserDto> HandleAsync(UpdateUserCommand command);
}

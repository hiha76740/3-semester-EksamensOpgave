using AuthService.FacadeLib.Commands.DTOs;

namespace AuthService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Removes the requested user.
/// </summary>
public interface IDeleteUserHandler
{
    /// <summary>
    /// Removes the requested user.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(DeleteAuthUserCommand command);
}

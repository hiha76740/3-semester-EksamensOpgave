using UserService.FacadeLib.Commands.DTOs;

namespace UserService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Creates the user profile from the registration details.
/// </summary>
public interface ICreateUserHandler
{
    /// <summary>
    /// Creates the user profile from the registration details.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(CreateUserCommand command);
}

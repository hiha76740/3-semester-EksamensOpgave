using AuthService.FacadeLib.Commands.DTOs;

namespace AuthService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Registers a sign-in account and queues an event to create its user profile.
/// </summary>
public interface IRegisterUserHandler
{
    /// <summary>
    /// Registers a sign-in account and queues an event to create its user profile.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(RegisterUserCommand command);

}

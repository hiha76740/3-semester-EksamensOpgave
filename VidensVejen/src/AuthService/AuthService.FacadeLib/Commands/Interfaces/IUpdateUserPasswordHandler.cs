using AuthService.FacadeLib.Commands.DTOs;

namespace AuthService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Changes the password for the sign-in account.
/// </summary>
public interface IUpdateUserPasswordHandler
{
    /// <summary>
    /// Changes the password for the sign-in account.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(UpdateAuthUserPasswordCommand command);

    /// <summary>
    /// Resets the password of an account selected by an authorized administrator.
    /// </summary>
    Task ResetAsync(Guid id, string password, byte[] rowVersion);
}

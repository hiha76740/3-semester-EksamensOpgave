namespace AuthService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the login user operation.
/// </summary>
/// <param name="Email">
/// The email used by the operation.
/// </param>
/// <param name="Password">
/// The password used by the operation.
/// </param>
public record LoginUserCommand(
    string Email,
    string Password
    );

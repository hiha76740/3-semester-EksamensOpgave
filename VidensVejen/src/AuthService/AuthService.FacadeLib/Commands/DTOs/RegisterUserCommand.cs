namespace AuthService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the register user operation.
/// </summary>
/// <param name="Firstname">
/// The user's first name.
/// </param>
/// <param name="Surname">
/// The user's surname.
/// </param>
/// <param name="Email">
/// The email used by the operation.
/// </param>
/// <param name="Password">
/// The password used by the operation.
/// </param>
/// <param name="PermissionsIds">
/// The permissions ids supplied for this operation.
/// </param>
public record RegisterUserCommand(
    string Firstname,
    string Surname,
    string Email,
    string Password,
    List<Guid> PermissionsIds
    );

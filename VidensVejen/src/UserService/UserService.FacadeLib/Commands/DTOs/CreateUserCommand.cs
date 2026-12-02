namespace UserService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the create user operation.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for create user.
/// </param>
/// <param name="Firstname">
/// The user's first name.
/// </param>
/// <param name="Surname">
/// The user's surname.
/// </param>
/// <param name="Email">
/// The email used by the operation.
/// </param>
public record CreateUserCommand(
    Guid Id,
    string Firstname,
    string Surname,
    string Email
    );

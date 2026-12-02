namespace UserService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the update user operation.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for update user.
/// </param>
/// <param name="Firstname">
/// The user's first name.
/// </param>
/// <param name="Surname">
/// The user's surname.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record UpdateUserCommand(
    Guid Id,
    string Firstname,
    string Surname,
    byte[] RowVersion
    );

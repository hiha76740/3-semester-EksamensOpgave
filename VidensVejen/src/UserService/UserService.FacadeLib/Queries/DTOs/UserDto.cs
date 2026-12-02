namespace UserService.FacadeLib.Queries.DTOs;

/// <summary>
/// Carries user data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for user.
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
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record UserDto(
    Guid Id,
    string Firstname,
    string Surname,
    string Email,
    byte[] RowVersion
    );

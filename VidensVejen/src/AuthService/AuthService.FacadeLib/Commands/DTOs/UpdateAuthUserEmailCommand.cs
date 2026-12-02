namespace AuthService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the update auth user email operation.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for update auth user email.
/// </param>
/// <param name="Email">
/// The email used by the operation.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record UpdateAuthUserEmailCommand(
    Guid Id,
    string Email,
    byte[] RowVersion);

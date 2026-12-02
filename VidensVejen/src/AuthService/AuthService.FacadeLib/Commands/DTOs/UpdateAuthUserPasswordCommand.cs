namespace AuthService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the update auth user password operation.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for update auth user password.
/// </param>
/// <param name="Password">
/// The password used by the operation.
/// </param>
/// <param name="OldPassword">
/// The old password used by the operation.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record UpdateAuthUserPasswordCommand(Guid Id, string Password, string OldPassword, byte[] RowVersion);

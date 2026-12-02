namespace AuthService.FacadeLib.Queries.DTOs;

/// <summary>
/// Carries auth user email data between application layers.
/// </summary>
/// <param name="Email">
/// The email used by the operation.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record AuthUserEmailDto(string Email, byte[] RowVersion);

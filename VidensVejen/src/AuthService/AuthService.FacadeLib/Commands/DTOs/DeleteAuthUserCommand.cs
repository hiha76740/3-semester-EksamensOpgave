namespace AuthService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the delete auth user operation.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for delete auth user.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record DeleteAuthUserCommand(
    Guid Id,
    byte[] RowVersion
    );

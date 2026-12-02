namespace AuthService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the update auth user permissions operation.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for update auth user permissions.
/// </param>
/// <param name="PermissionsIds">
/// The permissions ids supplied for this operation.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record UpdateAuthUserPermissionsCommand(
    Guid Id,
    List<Guid> PermissionsIds,
    byte[] RowVersion);

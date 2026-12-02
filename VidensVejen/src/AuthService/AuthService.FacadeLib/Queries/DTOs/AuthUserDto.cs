namespace AuthService.FacadeLib.Queries.DTOs;

/// <summary>
/// Carries sign-in account data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for auth user.
/// </param>
/// <param name="Email">
/// The email used by the operation.
/// </param>
/// <param name="Permissions">
/// The permissions supplied for this operation.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record AuthUserDto(
    Guid Id,
    string Email,
    IReadOnlyList<AccessPermissionDto> Permissions,
    byte[] RowVersion
    );

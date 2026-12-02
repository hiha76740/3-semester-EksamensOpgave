namespace AuthService.FacadeLib.Queries.DTOs;

/// <summary>
/// Carries permission data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for access permission.
/// </param>
/// <param name="Name">
/// The name in Danish.
/// </param>
public record AccessPermissionDto(
    Guid Id,
    string Name
    );

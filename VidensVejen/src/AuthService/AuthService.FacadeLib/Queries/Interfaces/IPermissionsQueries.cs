using AuthService.FacadeLib.Queries.DTOs;

namespace AuthService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Defines read operations for permissions.
/// </summary>
public interface IPermissionsQueries
{
    /// <summary>
    /// Retrieves all permissions for the request.
    /// </summary>
    /// <returns>
    /// The matching access permission entries.
    /// </returns>
    Task<IReadOnlyList<AccessPermissionDto>> GetAllPermissionsAsync();
}

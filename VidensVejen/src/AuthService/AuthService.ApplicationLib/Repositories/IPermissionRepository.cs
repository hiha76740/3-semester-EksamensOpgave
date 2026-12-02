using AuthService.DomainLib.Entities;

namespace AuthService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for permission.
/// </summary>
public interface IPermissionRepository
{
    /// <summary>
    /// Retrieves the requested permission by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get permission by id.
    /// </param>
    /// <returns>
    /// The resulting access permission, or null if no result is available.
    /// </returns>
    Task<AccessPermission?> GetPermissionByIdAsync(AccessPermissionId id);
}

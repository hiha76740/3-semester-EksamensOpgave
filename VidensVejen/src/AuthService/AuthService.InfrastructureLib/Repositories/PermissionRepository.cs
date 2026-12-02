using AuthService.ApplicationLib.Repositories;
using AuthService.DomainLib.Entities;
using AuthService.InfrastructureLib.Persistence;

namespace AuthService.InfrastructureLib.Repositories;


/// <summary>
/// Implements database access for permission.
/// </summary>
/// <param name="db">
/// The database context used to query and persist entities.
/// </param>
public class PermissionRepository(AuthUserDbContext db) : IPermissionRepository
{
    async Task<AccessPermission?> IPermissionRepository.GetPermissionByIdAsync(AccessPermissionId id)
    {
        return await db.Permissions.FindAsync(id);
    }
}

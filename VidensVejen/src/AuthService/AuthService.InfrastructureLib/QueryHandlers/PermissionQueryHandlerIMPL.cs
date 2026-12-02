using AuthService.FacadeLib.Queries.DTOs;
using AuthService.FacadeLib.Queries.Interfaces;
using AuthService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuthService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Projects permission data from the database for read operations.
/// </summary>
/// <param name="db">
/// The database context used to query and persist entities.
/// </param>
public class PermissionQueryHandlerIMPL(AuthUserDbContext db) : IPermissionsQueries
{
    /// <summary>
    /// Retrieves all permissions for the request.
    /// </summary>
    /// <returns>
    /// The matching access permission entries.
    /// </returns>
    async Task<IReadOnlyList<AccessPermissionDto>> IPermissionsQueries.GetAllPermissionsAsync()
    {
        return await db.Permissions
            .AsNoTracking()
            .Select(a =>
            new AccessPermissionDto(
                a.Id.Value,
                a.Name))
            .ToListAsync();
    }
}

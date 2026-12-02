using System.Security.Claims;
using VidensVejen.ContractsLib.Authentication;

namespace VidensVejen.BuildingBlocksLib.Helpers;

/// <summary>
/// Reads the current user identifier from the authenticated principal.
/// </summary>
public static class UserHelper
{
    /// <summary>
    /// Reads the current user identifier from the authenticated principal.
    /// </summary>
    /// <param name="user">
    /// The user used by the operation.
    /// </param>
    /// <returns>
    /// The resulting guid, or null if no result is available.
    /// </returns>
    public static Guid? GetCurrentUserId(ClaimsPrincipal user)
    {
        var stringUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        var idIsValid = Guid.TryParse(stringUserId, out var id);

        if (idIsValid == false)
            return null;

        return id;
    }

    /// <summary>
    /// Checks whether the principal has a claim for the required permission.
    /// </summary>
    /// <param name="user">
    /// The user supplied for this operation.
    /// </param>
    /// <param name="permission">
    /// The permission supplied for this operation.
    /// </param>
    /// <returns>
    /// True when the check succeeds; otherwise, false.
    /// </returns>
    public static bool IsValidPermission(ClaimsPrincipal user, string permission)
    {
        return user.HasClaim(CustomClaimTypes.Permission, permission);
    }
}

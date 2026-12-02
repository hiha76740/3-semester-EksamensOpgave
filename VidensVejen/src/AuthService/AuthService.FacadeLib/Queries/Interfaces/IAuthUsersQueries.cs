using AuthService.FacadeLib.Queries.DTOs;

namespace AuthService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Defines read operations for sign-in accounts.
/// </summary>
public interface IAuthUsersQueries
{
    /// <summary>
    /// Finds the sign-in accounts by its identifier.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get by id.
    /// </param>
    /// <returns>
    /// The resulting auth user, or null if no result is available.
    /// </returns>
    Task<AuthUserDto?> GetByIdAsync(Guid id);
    /// <summary>
    /// Returns the account details for the signed-in user.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get current user info.
    /// </param>
    /// <returns>
    /// The resulting auth user, or null if no result is available.
    /// </returns>
    Task<AuthUserDto?> GetCurrentUserInfo(Guid id);
}

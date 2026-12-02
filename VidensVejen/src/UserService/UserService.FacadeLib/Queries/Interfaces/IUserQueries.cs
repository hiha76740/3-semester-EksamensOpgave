using UserService.FacadeLib.Queries.DTOs;

namespace UserService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Defines read operations for user.
/// </summary>
public interface IUserQueries
{
    /// <summary>
    /// Retrieves the requested user by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get user by id.
    /// </param>
    /// <returns>
    /// The resulting user, or null if no result is available.
    /// </returns>
    Task<UserDto?> GetUserByIdAsync(Guid id);

    /// <summary>
    /// Retrieves all users for the request.
    /// </summary>
    /// <returns>
    /// The matching user entries.
    /// </returns>
    Task<IReadOnlyList<UserDto>> GetAllUsersAsync();
}

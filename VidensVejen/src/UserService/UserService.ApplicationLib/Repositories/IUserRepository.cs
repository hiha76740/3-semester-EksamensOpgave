using UserService.DomainLib.Entities;

namespace UserService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for user.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Checks whether the specified user exists.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for user exists.
    /// </param>
    /// <returns>
    /// True if the specified user exists; otherwise, false.
    /// </returns>
    Task<bool> UserExistsAsync(UserId id);

    /// <summary>
    /// Adds the user to the store.
    /// </summary>
    /// <param name="user">
    /// The user used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task AddAsync(User user);

    /// <summary>
    /// Retrieves the requested user by id.
    /// </summary>
    /// <param name="userId">
    /// The identifier of the associated user.
    /// </param>
    /// <returns>
    /// The resulting user, or null if no result is available.
    /// </returns>
    Task<User?> GetUserByIdAsync(UserId userId);

    /// <summary>
    /// Removes the user from the store.
    /// </summary>
    /// <param name="user">
    /// The user used by the operation.
    /// </param>
    void Delete(User user);

    /// <summary>
    /// Persists the pending changes.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task SaveAsync();

    /// <summary>
    /// Sets the expected version used to detect concurrent updates.
    /// </summary>
    /// <param name="user">
    /// The user used by the operation.
    /// </param>
    /// <param name="rowVersion">
    /// The concurrency version used to detect a change since the record was read.
    /// </param>
    void SetOriginalRowVersion(User user, byte[] rowVersion);
}

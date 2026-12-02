using AuthService.DomainLib.Entities;
using AuthService.DomainLib.ValueObjects;

namespace AuthService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for sign-in account.
/// </summary>
public interface IAuthUserRepository
{
    /// <summary>
    /// Checks whether an account with the supplied email address exists.
    /// </summary>
    /// <param name="email">
    /// The email used by the operation.
    /// </param>
    /// <returns>
    /// True if an account with the supplied email address exists; otherwise, false.
    /// </returns>
    Task<bool> EmailExistAsync(Email email);
    /// <summary>
    /// Registers a new user with the supplied account details.
    /// </summary>
    /// <param name="authUser">
    /// The auth user used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task RegisterAsync(AuthUser authUser);

    /// <summary>
    /// Retrieves the requested sign-in account by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get auth user by id.
    /// </param>
    /// <returns>
    /// The resulting auth user, or null if no result is available.
    /// </returns>
    Task<AuthUser?> GetAuthUserByIdAsync(AuthUserId id);
    /// <summary>
    /// Retrieves the requested sign-in account by email.
    /// </summary>
    /// <param name="email">
    /// The email used by the operation.
    /// </param>
    /// <returns>
    /// The resulting auth user, or null if no result is available.
    /// </returns>
    Task<AuthUser?> GetAuthUserByEmailAsync(Email email);

    /// <summary>
    /// Persists the pending changes.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task SaveAsync();

    /// <summary>
    /// Removes the sign-in account from the store.
    /// </summary>
    /// <param name="authUser">
    /// The auth user used by the operation.
    /// </param>
    void Delete(AuthUser authUser);

    /// <summary>
    /// Sets the expected version used to detect concurrent updates.
    /// </summary>
    /// <param name="authUser">
    /// The auth user used by the operation.
    /// </param>
    /// <param name="originalRowVersion">
    /// The version originally read by the caller, used for the concurrency check.
    /// </param>
    void SetOriginalRowVersion(AuthUser authUser, byte[] originalRowVersion);
}

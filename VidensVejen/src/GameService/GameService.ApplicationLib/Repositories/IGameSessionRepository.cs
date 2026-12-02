using GameService.DomainLib.Entities.Sessions;

namespace GameService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for quiz session.
/// </summary>
public interface IGameSessionRepository
{
    /// <summary>
    /// Adds the quiz session to the store.
    /// </summary>
    /// <param name="session">
    /// The session used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task AddAsync(GameSession session);

    /// <summary>
    /// Retrieves the requested session by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get session by id.
    /// </param>
    /// <returns>
    /// The resulting game session, or null if no result is available.
    /// </returns>
    Task<GameSession?> GetSessionByIdAsync(GameSessionId id);

    /// <summary>
    /// Persists the pending changes.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task SaveAsync();
}

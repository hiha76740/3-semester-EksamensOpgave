using StatisticsService.DomainLib.Entities;

namespace StatisticsService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for completed quiz result.
/// </summary>
public interface IGameResultRepository
{
    /// <summary>
    /// Adds the completed quiz result to the store.
    /// </summary>
    /// <param name="gameResult">
    /// The game result used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task AddAsync(GameResult gameResult);
}

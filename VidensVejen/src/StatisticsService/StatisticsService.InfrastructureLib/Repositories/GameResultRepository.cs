using StatisticsService.ApplicationLib.Repositories;
using StatisticsService.DomainLib.Entities;
using StatisticsService.InfrastructureLib.Persistence;

namespace StatisticsService.InfrastructureLib.Repositories;

/// <summary>
/// Implements database access for completed quiz result.
/// </summary>
/// <param name="db">
/// The database context used to query and persist entities.
/// </param>
public class GameResultRepository(StatisticsDbContext db) : IGameResultRepository
{
    async Task IGameResultRepository.AddAsync(GameResult gameResult)
    {
        await db.GameResults.AddAsync(gameResult);
    }
}

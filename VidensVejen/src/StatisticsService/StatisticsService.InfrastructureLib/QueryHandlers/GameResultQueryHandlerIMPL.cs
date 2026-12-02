using Microsoft.EntityFrameworkCore;
using StatisticsService.FacadeLib.Queries.DTOs;
using StatisticsService.FacadeLib.Queries.Interfaces;
using StatisticsService.InfrastructureLib.Persistence;

namespace StatisticsService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Provides query operations for quiz game results.
/// </summary>
/// <param name="db">
/// The database context used to access game-result statistics.
/// </param>
public class GameResultQueryHandlerIMPL(StatisticsDbContext db) : IGameResultQueries
{
    async Task<QuizAverageDto> IGameResultQueries.GetTodayAverageAsync(Guid quizId)
    {
        var today = DateTime.UtcNow.Date;

        var result = await db.GameResults
            .Where(r => r.QuizId == quizId && r.CompletedAt >= today)
            .GroupBy(r => r.QuizId)
            .Select(group => new
            {
                Average = group.Average(r => 100.0 * r.CorrectCount / r.TotalCount),
                Count = group.Count()
            })
            .SingleOrDefaultAsync();

        if (result == null)
        {
            return new QuizAverageDto(quizId, 0, 0);
        }

        var average = (int)Math.Round(result.Average, MidpointRounding.AwayFromZero);

        return new QuizAverageDto(quizId, average, result.Count);
    }
}

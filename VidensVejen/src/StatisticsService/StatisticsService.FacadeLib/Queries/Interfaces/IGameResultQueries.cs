using StatisticsService.FacadeLib.Queries.DTOs;

namespace StatisticsService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Defines queries for retrieving game result statistics.
/// </summary>
public interface IGameResultQueries
{

    /// <summary>
    /// Gets the average quiz result for today.
    /// </summary>
    /// <param name="quizId">
    /// The unique identifier of the quiz.
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the quiz's average result for today.
    /// </returns>
    Task<QuizAverageDto> GetTodayAverageAsync(Guid quizId);
}

namespace StatisticsService.FacadeLib.Queries.DTOs;

/// <summary>
/// Carries quiz average data between application layers.
/// </summary>
/// <param name="QuizId">
/// The identifier of the associated quiz.
/// </param>
/// <param name="AveragePercentage">
/// The average percentage used by the operation.
/// </param>
/// <param name="GameCount">
/// The game count used by the operation.
/// </param>
public record QuizAverageDto(
    Guid QuizId,
    int AveragePercentage,
    int GameCount
    );

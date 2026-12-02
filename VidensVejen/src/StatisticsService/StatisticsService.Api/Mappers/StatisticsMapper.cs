using StatisticsService.FacadeLib.Queries.DTOs;
using VidensVejen.ContractsLib.Responses.StatisticsService;

namespace StatisticsService.Api.Mappers;

/// <summary>
/// Maps statistics data between application layers.
/// </summary>
internal static class StatisticsMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static QuizAverageResponse AsResponse(this QuizAverageDto dto)
    {
        var output = new QuizAverageResponse(
            dto.QuizId,
            dto.AveragePercentage,
            dto.GameCount
            );

        return output;
    }
}

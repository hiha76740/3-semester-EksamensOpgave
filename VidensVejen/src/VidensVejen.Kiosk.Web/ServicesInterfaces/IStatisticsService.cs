using VidensVejen.ContractsLib.Responses.StatisticsService;

namespace VidensVejen.Kiosk.Web.ServicesInterfaces;

internal interface IStatisticsService
{
    Task<QuizAverageResponse> GetAverageAsync(Guid quizId);
}

using VidensVejen.ContractsLib.Responses.StatisticsService;

namespace VidensVejen.Kiosk.Web.ServicesInterfaces;

/// <summary>
/// 
/// </summary>
public interface IStatisticsService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="quizId"></param>
    /// <returns></returns>
    Task<QuizAverageResponse> GetAverageAsync(Guid quizId);
}

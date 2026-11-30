using System.Net.Http.Json;
using System.Text.Json;
using VidensVejen.ContractsLib.Responses.StatisticsService;
using VidensVejen.Kiosk.Web.ServicesInterfaces;

namespace VidensVejen.Kiosk.Web.Services;

internal sealed class StatisticsService(HttpClient httpClient) : IStatisticsService
{
    async Task<QuizAverageResponse> IStatisticsService.GetAverageAsync(Guid quizId)
    {
        return await httpClient.GetFromJsonAsync<QuizAverageResponse>($"/statistics-api/quizzes/{quizId:D}/average")
            ?? throw new JsonException("The quiz average response was empty.");
    }
}

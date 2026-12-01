using System.Net.Http.Json;
using System.Text.Json;
using VidensVejen.ContractsLib.Requests.GameService.Sessions;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;
using VidensVejen.ContractsLib.Responses.GameService.Sessions;
using VidensVejen.Kiosk.Web.ServicesInterfaces;

namespace VidensVejen.Kiosk.Web.Services;

internal sealed class GameService(HttpClient httpClient) : IGameService
{
    async Task<IReadOnlyList<QuizResponse>> IGameService.GetQuizzesAsync(Guid exhibitionId)
    {
        return await httpClient.GetFromJsonAsync<IReadOnlyList<QuizResponse>>($"/quizzes-api?exhibitionId={exhibitionId:D}")
            ?? throw new JsonException("The quiz list was empty.");
    }

    async Task<QuizResponse> IGameService.GetQuizAsync(Guid quizId)
    {
        return await httpClient.GetFromJsonAsync<QuizResponse>($"/quizzes-api/{quizId:D}")
            ?? throw new JsonException("The quiz response was empty.");
    }

    async Task<StartSessionResponse> IGameService.StartAsync(Guid quizId)
    {
        using var response = await httpClient.PostAsJsonAsync("/sessions-api", new StartSessionRequest(quizId));
        return await ReadResponseAsync<StartSessionResponse>(response);
    }

    async Task<AnswerResultResponse> IGameService.AnswerAsync(Guid sessionId, AnswerQuestionRequest answer)
    {
        using var response = await httpClient.PostAsJsonAsync($"/sessions-api/{sessionId:D}/answers", answer);
        return await ReadResponseAsync<AnswerResultResponse>(response);
    }

    async Task<SessionScoreResponse> IGameService.FinishAsync(Guid sessionId)
    {
        using var response = await httpClient.PostAsync($"/sessions-api/{sessionId:D}/finish", null);
        return await ReadResponseAsync<SessionScoreResponse>(response);
    }

    private static async Task<T> ReadResponseAsync<T>(HttpResponseMessage response) where T : class
    {
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new JsonException("The game response was empty.");
    }
}

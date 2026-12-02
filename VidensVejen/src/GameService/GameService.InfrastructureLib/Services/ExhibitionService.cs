using System.Net.Http.Json;
using Dapr.Client;
using GameService.ApplicationLib.Services;
using GameService.DomainLib.Entities.Quizzes;
using Microsoft.Extensions.Logging;

namespace GameService.InfrastructureLib.Services;

/// <summary>
/// Provides exhibition and exhibition draft management.
/// </summary>
/// <param name="daprClient">
/// The Dapr client used to communicate with the configured Dapr components.
/// </param>
/// <param name="logger">
/// The logger used to record activity and failures.
/// </param>
public class ExhibitionService(
    DaprClient daprClient,
    ILogger<ExhibitionService> logger) : IExhibitionService
{
    private readonly HttpClient _client = daprClient.CreateInvokableHttpClient("exhibitionservice-api");

    private readonly string _baseUrl = "/v1/exhibitions";

    async Task<bool> IExhibitionService.QuizInUseAsync(QuizId quizId)
    {
        try
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Starting check for quiz in use with id: {QuizId}", quizId.Value);

            using var response = await _client.GetAsync($"{_baseUrl}/quiz/inuse?id={quizId.Value}");

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Quiz {Id} came back with status code: {StatusCode}", quizId.Value, response.StatusCode);

            var responseError = await response.Content.ReadAsStringAsync();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Quiz {Id} came back with response as string: {Response}", quizId.Value, responseError);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<bool>();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Quiz {Id} result is: {Result}", quizId.Value, result);

            return result;
        }
        catch (Exception ex)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.LogError("Error {ErrorMessage}", ex.Message);

                if (ex.InnerException != null)
                    logger.LogError("InnerException Error {Error}", ex.InnerException.Message);
            }

            throw;
        }
    }
}

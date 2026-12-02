using System.Net.Http.Json;
using Dapr.Client;
using ExhibitionService.ApplicationLib.Services;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using Microsoft.Extensions.Logging;

namespace ExhibitionService.InfrastructureLib.Services;
/// <summary>
/// Provides image lookup and management.
/// </summary>
/// <param name="daprClient">
/// The Dapr client used to communicate with the configured Dapr components.
/// </param>
/// <param name="logger">
/// The logger used to record activity and failures.
/// </param>
public class ImageService(
    DaprClient daprClient,
    ILogger<ImageService> logger
    ) : IImageService
{
    private readonly HttpClient _client = daprClient.CreateInvokableHttpClient("imageservice-api");

    private readonly string _baseUrl = "/v1/images";

    async Task<bool> IImageService.ExistsAsync(ImageId imageId)
    {
        try
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Starting check for image exists with id: {ImageId}", imageId.Value);

            using var response = await _client.GetAsync($"{_baseUrl}/exists?id={imageId.Value}");

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Image {Id} came back with status code: {StatusCode}", imageId.Value, response.StatusCode);

            var responseError = await response.Content.ReadAsStringAsync();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Image {Id} came back with response as string: {Response}", imageId.Value, responseError);


            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<bool>();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Image {Id} result is: {Result}", imageId.Value, result);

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

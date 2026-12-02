using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;
using VidensVejen.Web.ServicesInterfaces;

namespace VidensVejen.Web.Services;

/// <summary>
/// Provides exhibition and exhibition draft management.
/// </summary>
/// <param name="httpClient">
/// The HTTP client used to call the configured API.
/// </param>
public class ExhibitionService(HttpClient httpClient) : IExhibitionService
{
    private const string BaseUrl = "/exhibitions-api";

    async Task<IReadOnlyList<ExhibitionNameResponse>> IExhibitionService.GetAllNamesAsync()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/names");

        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        using var response = await httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var names = await response.Content.ReadFromJsonAsync<IReadOnlyList<ExhibitionNameResponse>>()
            ?? throw new JsonException("Could not deserialize exhibition names");

        return names;
    }

    async Task IExhibitionService.DeletePublishedAsync(Guid exhibitionId, DeleteExhibitionRequest deleteRequest)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"{BaseUrl}/{exhibitionId:D}")
        {
            Content = JsonContent.Create(deleteRequest)
        };
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }

    async Task<HttpStatusCode> IExhibitionService.PublishAsync(PublishExhibitionRequest exhibition)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, BaseUrl)
        {
            Content = JsonContent.Create(exhibition)
        };
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        using var response = await httpClient.SendAsync(request);

        return response.StatusCode;
    }

    async Task<ExhibitionResponse> IExhibitionService.GetPublishedAsync(Guid exhibitionId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/{exhibitionId:D}");
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ExhibitionResponse>()
            ?? throw new JsonException("The published exhibition response was empty.");
    }

    async Task IExhibitionService.PublishRevisionAsync(Guid draftId, PublishExhibitionRequest exhibition)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}/publish-revision/{draftId:D}")
        {
            Content = JsonContent.Create(exhibition)
        };
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}

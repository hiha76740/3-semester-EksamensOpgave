using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;
using VidensVejen.Web.ServicesInterfaces;

namespace VidensVejen.Web.Services;

/// <summary>
/// Represents exhibition draft service.
/// </summary>
/// <param name="httpClient">
/// The http client supplied for this operation.
/// </param>
public class ExhibitionDraftService(HttpClient httpClient) : IExhibitionDraftService
{
    private const string DraftBaseUrl = "/exhibitions-drafts-api";

    async Task<Guid> IExhibitionDraftService.CreateDraftAsync()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, DraftBaseUrl);
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var id = await response.Content.ReadFromJsonAsync<Guid>();
        if (id == Guid.Empty)
        {
            throw new JsonException("The draft identifier was empty.");
        }

        return id;
    }

    async Task<CreatedExhibitionRevisionResponse> IExhibitionDraftService.CreateRevisionDraftAsync(Guid exhibitionId, UpdateExhibitionDraftRequest draft)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{DraftBaseUrl}/from-exhibition/{exhibitionId:D}")
        {
            Content = JsonContent.Create(draft)
        };
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var revision = await response.Content.ReadFromJsonAsync<CreatedExhibitionRevisionResponse>();
        if (revision == null || revision.Id == Guid.Empty || revision.RowVersion == null || revision.RowVersion.Length == 0)
        {
            throw new JsonException("The revision draft response is missing its identifier or row version.");
        }

        return revision;
    }

    async Task IExhibitionDraftService.DeleteDraftAsync(Guid draftId, DeleteExhibitionDraftRequest deleteRequest)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"{DraftBaseUrl}/{draftId:D}")
        {
            Content = JsonContent.Create(deleteRequest)
        };
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }

    async Task<ExhibitionDraftResponse> IExhibitionDraftService.GetDraftAsync(Guid draftId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{DraftBaseUrl}/{draftId:D}");
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ExhibitionDraftResponse>()
            ?? throw new JsonException("The exhibition draft response was empty.");
    }

    async Task<IReadOnlyList<ExhibitionDraftResponse>> IExhibitionDraftService.GetDraftsAsync()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, DraftBaseUrl);
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<IReadOnlyList<ExhibitionDraftResponse>>()
            ?? throw new JsonException("The exhibition drafts response was empty.");
    }

    async Task<UpdateExhibitionDraftResponse> IExhibitionDraftService.SaveDraftAsync(Guid draftId, UpdateExhibitionDraftRequest draft)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, $"{DraftBaseUrl}/{draftId}")
        {
            Content = JsonContent.Create(draft)
        };
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UpdateExhibitionDraftResponse>()
            ?? throw new JsonException("The draft version was empty.");
    }
}

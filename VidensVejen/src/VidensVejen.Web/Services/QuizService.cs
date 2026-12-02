using System.Text.Json;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using VidensVejen.ContractsLib.Requests.GameService.Drafts;
using VidensVejen.ContractsLib.Requests.GameService.Quizzes;
using VidensVejen.Web.ServicesInterfaces;
using VidensVejen.ContractsLib.Responses.GameService.Drafts;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;

namespace VidensVejen.Web.Services;

/// <summary>
/// Provides quiz and quiz draft management.
/// </summary>
public class QuizService(HttpClient httpClient) : IQuizService
{
    private const string BaseUrl = "/quizzes-api";

    private const string DraftUrl = "/quiz-drafts-api";

    async Task<QuizIdResponse> IQuizService.PublishAsync(Guid draftId, PublishQuizRequest quiz)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}?quizDraftId={draftId:D}")
        {
            Content = JsonContent.Create(quiz)
        };
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        using var response = await httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var quizId = await response.Content.ReadFromJsonAsync<QuizIdResponse>();
        if (quizId == null || quizId.QuizId == Guid.Empty)
        {
            throw new JsonException("The published quiz response did not contain an identifier.");
        }

        return quizId;
    }

    async Task<Guid> IQuizService.CreateDraftAsync()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, DraftUrl);
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var draft = await response.Content.ReadFromJsonAsync<QuizDraftIdResponse>();
        if (draft == null || draft.QuizDraftId == Guid.Empty)
        {
            throw new JsonException("The quiz draft response did not contain an identifier.");
        }

        return draft.QuizDraftId;
    }

    async Task IQuizService.SaveDraftAsync(Guid draftId, UpdateQuizDraftRequest quiz)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, $"{DraftUrl}/{draftId:D}")
        {
            Content = JsonContent.Create(quiz)
        };
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }

    Task<IReadOnlyList<QuizDraftResponse>> IQuizService.GetDraftsAsync()
    {
        return GetAsync<IReadOnlyList<QuizDraftResponse>>(DraftUrl);
    }

    Task<IReadOnlyList<QuizResponse>> IQuizService.GetPublishedAsync()
    {
        return GetAsync<IReadOnlyList<QuizResponse>>($"{BaseUrl}/admin");
    }

    Task<IReadOnlyList<QuizResponse>> IQuizService.GetPublishedForExhibitionAsync(Guid exhibitionId)
    {
        return GetAsync<IReadOnlyList<QuizResponse>>($"{BaseUrl}?exhibitionId={exhibitionId:D}");
    }

    Task<QuizDraftResponse> IQuizService.GetDraftAsync(Guid id)
    {
        return GetAsync<QuizDraftResponse>($"{DraftUrl}/{id:D}");
    }

    Task<QuizResponse> IQuizService.GetPublishedAsync(Guid id)
    {
        return GetAsync<QuizResponse>($"{BaseUrl}/{id:D}");
    }

    Task IQuizService.DeleteDraftAsync(Guid id, DeleteQuizDraftRequest request)
    {
        return DeleteAsync($"{DraftUrl}/{id:D}", request);
    }

    Task IQuizService.DeletePublishedAsync(Guid id, DeleteQuizRequest request)
    {
        return DeleteAsync($"{BaseUrl}/{id:D}", request);
    }

    private async Task<T> GetAsync<T>(string url) where T : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new JsonException("The quiz response was empty.");
    }

    private async Task DeleteAsync<T>(string url, T body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, url)
        {
            Content = JsonContent.Create(body)
        };
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        using var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}

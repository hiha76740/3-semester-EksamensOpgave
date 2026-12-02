using System.Net.Http.Json;
using System.Text.Json;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;
using VidensVejen.Kiosk.Web.ServicesInterfaces;

namespace VidensVejen.Kiosk.Web.Services;

internal sealed class ExhibitionService(HttpClient httpClient) : IExhibitionService
{

    async Task<IReadOnlyList<ExhibitionNameResponse>> IExhibitionService.GetNamesAsync()
    {
        return await httpClient.GetFromJsonAsync<IReadOnlyList<ExhibitionNameResponse>>("/exhibitions-api/names")
            ?? throw new JsonException("The exhibition list was empty.");
    }

    async Task<ExhibitionResponse> IExhibitionService.GetAsync(Guid id)
    {
        return await httpClient.GetFromJsonAsync<ExhibitionResponse>($"/exhibitions-api/{id:D}")
            ?? throw new JsonException("The exhibition response was empty.");
    }
}

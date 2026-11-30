using System.Net.Http.Json;
using System.Text.Json;
using VidensVejen.ContractsLib.Responses.ImageService;
using VidensVejen.Kiosk.Web.ServicesInterfaces;

namespace VidensVejen.Kiosk.Web.Services;

internal sealed class ImageService(HttpClient httpClient) : IImageService
{
    async Task<string> IImageService.GetUrlAsync(Guid id)
    {
        var image = await httpClient.GetFromJsonAsync<ImageUrlResponse>($"/images-api/{id:D}")
            ?? throw new JsonException("The image response was empty.");
        return new Uri(httpClient.BaseAddress!, image.Url).ToString();
    }
}

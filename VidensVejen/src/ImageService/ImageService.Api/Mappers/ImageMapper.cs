using ImageService.FacadeLib.Commands.DTOs;
using ImageService.FacadeLib.Queries.DTOs;
using VidensVejen.ContractsLib.Requests.ImageService;
using VidensVejen.ContractsLib.Responses.ImageService;

namespace ImageService.Api.Mappers;


/// <summary>
/// Maps image data between application layers.
/// </summary>
internal static class ImageMapper
{
    /// <summary>
    /// Maps the input to the corresponding delete command.
    /// </summary>
    internal static DeleteImageCommand AsDeleteCommand(this DeleteImageRequest request, Guid id)
    {
        var output = new DeleteImageCommand(
            id,
            request.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static ImageResponse AsResponse(this ImageDto dto, string url)
    {
        var output = new ImageResponse(
            dto.Id,
            dto.StorageKey,
            dto.Extension,
            dto.RowVersion,
            url
            );

        return output;
    }
}

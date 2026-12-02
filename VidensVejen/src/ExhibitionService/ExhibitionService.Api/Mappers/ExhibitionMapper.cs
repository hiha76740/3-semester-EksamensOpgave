using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;
using ExhibitionService.FacadeLib.Queries.DTOs.Exhibitions;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;

namespace ExhibitionService.Api.Mappers;

/// <summary>
/// Maps exhibition data between application layers.
/// </summary>
internal static class ExhibitionMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static ExhibitionResponse AsResponse(this ExhibitionDto dto)
    {
        var output = new ExhibitionResponse(
            dto.Id,
            dto.Name,
            dto.NameEn,
            dto.MascotImageId,
            dto.FrameImageId,
            dto.FontKey,
            dto.Subjects
            .Select(
                s => s.AsResponse())
            .ToList(),
            dto.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding publish command.
    /// </summary>
    internal static PublishExhibitionCommand AsPublishCommand(this PublishExhibitionRequest request)
    {
        var output = new PublishExhibitionCommand(
            request.Id,
            request.ExhibitionName,
            request.ExhibitionNameEn,
            request.MascotImageId,
            request.FrameImageId,
            request.FontKey,
            request.Subjects
            .Select(
                s => s.AsPublishCommand())
            .ToList(),
            request.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding name response.
    /// </summary>
    internal static ExhibitionNameResponse AsNameResponse(this ExhibitionNameDto dto)
    {
        var output = new ExhibitionNameResponse(
            dto.Id,
            dto.Name,
            dto.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding delete command.
    /// </summary>
    internal static DeleteExhibitionCommand AsDeleteCommand(this DeleteExhibitionRequest request, Guid exhibitionId)
    {
        var output = new DeleteExhibitionCommand(
            exhibitionId,
            request.RowVersion);

        return output;
    }
}

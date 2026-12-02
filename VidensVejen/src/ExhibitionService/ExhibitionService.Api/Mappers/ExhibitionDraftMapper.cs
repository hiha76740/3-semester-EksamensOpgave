using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;
using ExhibitionService.FacadeLib.Queries.DTOs.Drafts;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;

namespace ExhibitionService.Api.Mappers;

/// <summary>
/// Maps exhibition draft data between application layers.
/// </summary>
internal static class ExhibitionDraftMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static ExhibitionDraftResponse AsResponse(this ExhibitionDraftDto dto)
    {
        var output = new ExhibitionDraftResponse(
            dto.Id,
            dto.Name,
            dto.NameEn,
            dto.MascotImageId,
            dto.FrameImageId,
            dto.FontKey,
            dto.SourceExhibitionId,
            dto.RowVersion,
            dto.SubjectDrafts
            .Select(
                sd => sd.AsResponse())
            .ToList()
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding update draft command.
    /// </summary>
    internal static UpdateExhibitionDraftCommand AsUpdateDraftCommand(this UpdateExhibitionDraftRequest request, Guid id)
    {
        var output = new UpdateExhibitionDraftCommand(
            id,
            request.Name,
            request.NameEn,
            request.MascotImageId,
            request.FrameImageId,
            request.FontKey,
            request.SubjectDrafts
            .Select(
                sd => sd.AsUpdateDraftCommand())
            .ToList(),
            request.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding delete draft command.
    /// </summary>
    internal static DeleteExhibitionDraftCommand AsDeleteDraftCommand(this DeleteExhibitionDraftRequest request, Guid exhibitionDraftId)
    {
        var output = new DeleteExhibitionDraftCommand(
            exhibitionDraftId,
            request.RowVersion);

        return output;
    }
}

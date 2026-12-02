using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;
using ExhibitionService.FacadeLib.Queries.DTOs.Drafts;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;

namespace ExhibitionService.Api.Mappers;

/// <summary>
/// Maps topic draft data between application layers.
/// </summary>
internal static class TopicDraftMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static TopicDraftResponse AsResponse(this TopicDraftDto dto)
    {
        var output = new TopicDraftResponse(
            dto.Title,
            dto.TitleEn,
            dto.Description,
            dto.DescriptionEn,
            dto.Body,
            dto.BodyEn,
            dto.CalloutLabel,
            dto.CalloutLabelEn,
            dto.CalloutText,
            dto.CalloutTextEn,
            dto.Quote,
            dto.QuoteEn,
            dto.ButtonColor,
            dto.TextColor
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding update draft command.
    /// </summary>
    internal static UpdateTopicDraftCommand AsUpdateDraftCommand(this UpdateTopicDraftRequest request)
    {
        var output = new UpdateTopicDraftCommand(
            request.Title,
            request.TitleEn,
            request.Description,
            request.DescriptionEn,
            request.Body,
            request.BodyEn,
            request.CalloutLabel,
            request.CalloutLabelEn,
            request.CalloutText,
            request.CalloutTextEn,
            request.Quote,
            request.QuoteEn,
            request.ButtonColor,
            request.TextColor
            );

        return output;
    }
}

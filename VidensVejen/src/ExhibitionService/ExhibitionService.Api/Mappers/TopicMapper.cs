using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;
using ExhibitionService.FacadeLib.Queries.DTOs.Exhibitions;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;

namespace ExhibitionService.Api.Mappers;

/// <summary>
/// Maps topic data between application layers.
/// </summary>
internal static class TopicMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static TopicResponse AsResponse(this TopicDto dto)
    {
        var output = new TopicResponse(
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
    /// Maps the input to the corresponding publish command.
    /// </summary>
    internal static PublishTopicCommand AsPublishCommand(this PublishTopicRequest request)
    {
        var output = new PublishTopicCommand(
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
            request.Qoute,
            request.QouteEn,
            request.ButtonColor,
            request.TextColor
            );

        return output;
    }
}

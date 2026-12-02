using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;
using ExhibitionService.FacadeLib.Queries.DTOs.Exhibitions;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;

namespace ExhibitionService.Api.Mappers;

/// <summary>
/// Maps subject data between application layers.
/// </summary>
internal static class SubjectMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static SubjectResponse AsResponse(this SubjectDto dto)
    {
        var output = new SubjectResponse(
            dto.Id,
            dto.Slug,
            dto.Title,
            dto.TitleEn,
            dto.Description,
            dto.DescriptionEn,
            dto.QuizId,
            dto.ButtonColor,
            dto.TextColor,
            dto.Topics
            .Select(
                t => t.AsResponse())
            .ToList(),
            dto.Layout
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding publish command.
    /// </summary>
    internal static PublishSubjectCommand AsPublishCommand(this PublishSubjectRequest request)
    {
        var output = new PublishSubjectCommand(
            request.Title,
            request.TitleEn,
            request.Slug,
            request.Description,
            request.DescriptionEn,
            request.QuizId,
            request.ButtonColor,
            request.TextColor,
            request.Topics
            .Select(
                t => t.AsPublishCommand())
            .ToList(),
            request.Layout
            );

        return output;
    }
}

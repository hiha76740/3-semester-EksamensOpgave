using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;
using ExhibitionService.FacadeLib.Queries.DTOs.Drafts;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;

namespace ExhibitionService.Api.Mappers;

/// <summary>
/// Maps subject draft data between application layers.
/// </summary>
internal static class SubjectDraftMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static SubjectDraftResponse AsResponse(this SubjectDraftDto dto)
    {
        var output = new SubjectDraftResponse(
            dto.Id,
            dto.Title,
            dto.TitleEn,
            dto.Slug,
            dto.Description,
            dto.DescriptionEn,
            dto.QuizId,
            dto.QuizDraftId,
            dto.IsQuiz,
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
    /// Maps the input to the corresponding update draft command.
    /// </summary>
    internal static UpdateSubjectDraftCommand AsUpdateDraftCommand(this UpdateSubjectDraftRequest request)
    {
        var output = new UpdateSubjectDraftCommand(
            request.Id,
            request.Title,
            request.TitleEn,
            request.Slug,
            request.Description,
            request.DescriptionEn,
            request.QuizId,
            request.QuizDraftId,
            request.IsQuiz,
            request.ButtonColor,
            request.TextColor,
            request.TopicDrafts
            .Select(
                td => td.AsUpdateDraftCommand())
            .ToList(),
            request.Layout
            );

        return output;
    }
}

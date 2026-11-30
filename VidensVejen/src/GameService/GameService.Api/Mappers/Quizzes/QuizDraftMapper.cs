using GameService.FacadeLib.Commands.DTOs.Drafts;
using GameService.FacadeLib.Queries.DTOs.Drafts;
using VidensVejen.ContractsLib.Requests.GameService.Drafts;
using VidensVejen.ContractsLib.Responses.GameService.Drafts;

namespace GameService.Api.Mappers.Quizzes;

internal static class QuizDraftMapper
{
    internal static QuizDraftResponse AsResponse(this QuizDraftDto dto)
    {
        var output = new QuizDraftResponse(
            dto.Id,
            dto.Title,
            dto.TitleEn,
            dto.ExhibitionId,
            dto.QuizLayout,
            dto.EndMessage,
            dto.EndMessageEn,
            dto.Questions
            .Select(
                q => q.AsResponse())
            .ToList(),
            dto.Instruction,
            dto.InstructionEn,
            dto.RowVersion
            );

        return output;
    }

    internal static QuestionDraftResponse AsResponse(this QuestionDraftDto dto)
    {
        var output = new QuestionDraftResponse(
            dto.Id,
            dto.Text,
            dto.TextEn,
            dto.Choices
            .Select(
                c => c.AsResponse())
            .ToList()
            );

        return output;
    }

    internal static ChoiceDraftResponse AsResponse(this ChoiceDraftDto dto)
    {
        var output = new ChoiceDraftResponse(
            dto.Text,
            dto.TextEn,
            dto.CorrectAnswer,
            dto.Feedback,
            dto.FeedbackEn
            );

        return output;
    }

    internal static UpdateQuizDraftCommand AsUpdateCommand(this UpdateQuizDraftRequest request, Guid draftId)
    {
        var output = new UpdateQuizDraftCommand(
            draftId,
            request.Title,
            request.TitleEn,
            request.ExhibitionId,
            request.QuizLayout,
            request.Questions?.Select(q => q.AsUpdateCommand()).ToList(),
            request.EndMessage,
            request.EndMessageEn,
            request.Instruction,
            request.InstructionEn,
            request.RowVersion
            );

        return output;
    }

    internal static DeleteQuizDraftCommand AsDeleteCommand(this DeleteQuizDraftRequest request, Guid draftId)
    {
        var output = new DeleteQuizDraftCommand(
            draftId,
            request.RowVersion
            );

        return output;
    }
}

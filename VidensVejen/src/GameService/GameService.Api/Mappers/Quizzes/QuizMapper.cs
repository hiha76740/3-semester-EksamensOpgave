using GameService.FacadeLib.Commands.DTOs.Quizzes;
using GameService.FacadeLib.Queries.DTOs.Quizzes;
using VidensVejen.ContractsLib.Requests.GameService.Quizzes;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;

namespace GameService.Api.Mappers.Quizzes;

internal static class QuizMapper
{
    internal static PublishQuizCommand AsPublishCommand(this PublishQuizRequest request, Guid draftId)
    {
        var output = new PublishQuizCommand(
            draftId,
            request.Title,
            request.TitleEn,
            request.ExhibitionId,
            request.QuizLayout,
            request.Questions
            .Select(
                q => q.AsCreateCommand())
            .ToList(),
             request.EndMessage,
             request.EndMessageEn,
             request.Instruction,
             request.InstructionEn,
             request.DraftRowVersion
        );

        return output;
    }

    internal static QuizResponse AsResponse(this QuizDto dto)
    {
        var output = new QuizResponse(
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

    internal static DeleteQuizCommand AsDeleteCommand(this DeleteQuizRequest request, Guid draftId)
    {
        var output = new DeleteQuizCommand(
            draftId,
            request.RowVersion
            );

        return output;
    }
}

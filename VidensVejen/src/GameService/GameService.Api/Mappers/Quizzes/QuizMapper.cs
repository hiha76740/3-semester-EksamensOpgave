using GameService.FacadeLib.Commands.DTOs.Quizzes;
using GameService.FacadeLib.Queries.DTOs.Quizzes;
using VidensVejen.ContractsLib.Requests.GameService.Quizzes;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;

namespace GameService.Api.Mappers.Quizzes;

/// <summary>
/// Maps quiz data between application layers.
/// </summary>
internal static class QuizMapper
{
    /// <summary>
    /// Maps the input to the corresponding publish command.
    /// </summary>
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

    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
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

    /// <summary>
    /// Maps the input to the corresponding delete command.
    /// </summary>
    internal static DeleteQuizCommand AsDeleteCommand(this DeleteQuizRequest request, Guid draftId)
    {
        var output = new DeleteQuizCommand(
            draftId,
            request.RowVersion
            );

        return output;
    }
}

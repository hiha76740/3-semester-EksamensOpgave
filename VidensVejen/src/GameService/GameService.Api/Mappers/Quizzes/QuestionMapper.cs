using GameService.FacadeLib.Commands.DTOs.Quizzes;
using GameService.FacadeLib.Queries.DTOs.Quizzes;
using VidensVejen.ContractsLib.Requests.GameService.Quizzes;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;

namespace GameService.Api.Mappers.Quizzes;

internal static class QuestionMapper
{
    internal static PublishQuestionCommand AsCreateCommand(this PublishQuestionRequest request)
    {
        var output = new PublishQuestionCommand(
            request.Text,
            request.TextEn,
            request.Choices
            .Select(
                q => q.AsCreateCommand())
            .ToList()
        );

        return output;
    }

    internal static QuestionResponse AsResponse(this QuestionDto dto)
    {
        var output = new QuestionResponse(
            dto.Id,
            dto.Text,
            dto.TextEn,
            dto.Choices
            .Select(
                q => q.AsResponse())
            .ToList()
            );

        return output;
    }
}

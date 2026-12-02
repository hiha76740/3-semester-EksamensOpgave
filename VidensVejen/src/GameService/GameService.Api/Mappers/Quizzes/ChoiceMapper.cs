using GameService.FacadeLib.Commands.DTOs.Quizzes;
using GameService.FacadeLib.Queries.DTOs.Quizzes;
using VidensVejen.ContractsLib.Requests.GameService.Quizzes;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;

namespace GameService.Api.Mappers.Quizzes;

/// <summary>
/// Maps choice data between application layers.
/// </summary>
internal static class ChoiceMapper
{
    /// <summary>
    /// Maps the input to the corresponding create command.
    /// </summary>
    internal static PublishChoiceCommand AsCreateCommand(this PublishChoiceRequest request)
    {
        var output = new PublishChoiceCommand(
            request.Text,
            request.TextEn,
            request.CorrectAnswer,
            request.Feedback,
            request.FeedbackEn
            );

        return output;
    }

    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static ChoiceResponse AsResponse(this ChoiceDto dto)
    {
        var output = new ChoiceResponse(
            dto.Text,
            dto.TextEn,
            dto.CorrectAnswer,
            dto.Feedback,
            dto.FeedbackEn
            );

        return output;
    }
}

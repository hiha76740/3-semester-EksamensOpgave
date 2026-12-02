using GameService.FacadeLib.Commands.DTOs.Drafts;
using VidensVejen.ContractsLib.Requests.GameService.Drafts;

namespace GameService.Api.Mappers.Quizzes;

/// <summary>
/// Maps question draft data between application layers.
/// </summary>
internal static class QuestionDraftMapper
{
    /// <summary>
    /// Maps the input to the corresponding update command.
    /// </summary>
    internal static UpdateQuestionDraftCommand AsUpdateCommand(this UpdateQuestionDraftRequest request)
    {
        var output = new UpdateQuestionDraftCommand(
            request.Text,
            request.TextEn,
            request.Choices?.Select(
                c => c.AsUpdateCommand())
            .ToList()
            );

        return output;
    }
}

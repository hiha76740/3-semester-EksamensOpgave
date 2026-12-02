using GameService.FacadeLib.Commands.DTOs.Drafts;
using VidensVejen.ContractsLib.Requests.GameService.Drafts;

namespace GameService.Api.Mappers.Quizzes;

/// <summary>
/// Maps choice draft data between application layers.
/// </summary>
internal static class ChoiceDraftMapper
{
    /// <summary>
    /// Maps the input to the corresponding update command.
    /// </summary>
    internal static UpdateChoiceDraftCommand AsUpdateCommand(this UpdateChoiceDraftRequest request)
    {
        var output = new UpdateChoiceDraftCommand(
            request.Text,
            request.TextEn,
            request.CorrectAnswer,
            request.Feedback,
            request.FeedbackEn
            );

        return output;
    }
}

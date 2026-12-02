using VidensVejen.ContractsLib.Requests.GameService.Sessions;
using VidensVejen.ContractsLib.Responses.GameService.Sessions;
using GameService.FacadeLib.Commands.DTOs.Sessions;
using GameService.FacadeLib.Queries.DTOs.Sessions;

namespace GameService.Api.Mappers.Sessions;

/// <summary>
/// Maps session data between application layers.
/// </summary>
internal static class SessionMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static StartSessionResponse AsResponse(this StartSessionDto dto)
    {
        var output = new StartSessionResponse(
            dto.SessionId,
            dto.Quiz.AsResponse()
            );

        return output;
    }

    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static PlayQuizResponse AsResponse(this PlayQuizDto dto)
    {
        var output = new PlayQuizResponse(
            dto.Id,
            dto.Title,
            dto.TitleEn,
            dto.QuizLayout,
            dto.EndMessage,
            dto.EndMessageEn,
            dto.Questions
            .Select(
                q => q.AsResponse())
            .ToList()
            );

        return output;
    }

    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static PlayQuestionResponse AsResponse(this PlayQuestionDto dto)
    {
        var output = new PlayQuestionResponse(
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

    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static PlayChoiceResponse AsResponse(this PlayChoiceDto dto)
    {
        var output = new PlayChoiceResponse(
            dto.Index,
            dto.Text,
            dto.TextEn
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding command.
    /// </summary>
    internal static AnswerQuestionCommand AsCommand(this AnswerQuestionRequest request, Guid sessionId)
    {
        var output = new AnswerQuestionCommand(
            sessionId,
            request.QuestionId,
            request.ChoiceIndex
            );

        return output;
    }

    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static AnswerResultResponse AsResponse(this AnswerResultDto dto)
    {
        var output = new AnswerResultResponse(
            dto.IsCorrect,
            dto.Feedback,
            dto.FeedbackEn,
            dto.CorrectAnswer,
            dto.CorrectAnswerEn
            );

        return output;
    }

    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static SessionScoreResponse AsResponse(this SessionScoreDto dto)
    {
        var output = new SessionScoreResponse(
            dto.CorrectCount,
            dto.TotalCount,
            dto.Percentage
            );

        return output;
    }
}

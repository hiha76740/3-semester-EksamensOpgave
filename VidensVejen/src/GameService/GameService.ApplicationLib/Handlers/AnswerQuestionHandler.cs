using GameService.ApplicationLib.Repositories;
using GameService.DomainLib.Entities.Sessions;
using GameService.FacadeLib.Commands.DTOs.Sessions;
using GameService.FacadeLib.Commands.Interfaces;
using GameService.FacadeLib.Queries.DTOs.Sessions;
using VidensVejen.SharedKernelLib.Exceptions;

namespace GameService.ApplicationLib.Handlers;

/// <summary>
/// Records the selected choice and returns feedback for the question.
/// </summary>
/// <param name="sessionRepo">
/// The repository used to retrieve and persist session data.
/// </param>
/// <param name="quizRepo">
/// The repository used to retrieve and persist quiz data.
/// </param>
public class AnswerQuestionHandler(IGameSessionRepository sessionRepo, IQuizRepository quizRepo) : IAnswerQuestionHandler
{
    async Task<AnswerResultDto> IAnswerQuestionHandler.HandleAsync(AnswerQuestionCommand command)
    {
        var session = await sessionRepo.GetSessionByIdAsync(new GameSessionId(command.SessionId))
            ?? throw new NotFoundException("Session was not found");

        var quiz = await quizRepo.GetQuizByIdAsync(session.QuizId)
            ?? throw new NotFoundException("Quiz was not found");

        var result = session.Answer(quiz, command.QuestionId, command.ChoiceIndex);

        await sessionRepo.SaveAsync();

        return new AnswerResultDto(result.IsCorrect, result.Feedback, result.FeedbackEn, result.CorrectAnswer, result.CorrectAnswerEn);
    }
}

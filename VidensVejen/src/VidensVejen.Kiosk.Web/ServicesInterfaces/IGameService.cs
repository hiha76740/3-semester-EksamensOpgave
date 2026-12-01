using VidensVejen.ContractsLib.Requests.GameService.Sessions;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;
using VidensVejen.ContractsLib.Responses.GameService.Sessions;

namespace VidensVejen.Kiosk.Web.ServicesInterfaces;

internal interface IGameService
{
    Task<IReadOnlyList<QuizResponse>> GetQuizzesAsync(Guid exhibitionId);

    Task<QuizResponse> GetQuizAsync(Guid quizId);

    Task<StartSessionResponse> StartAsync(Guid quizId);

    Task<AnswerResultResponse> AnswerAsync(Guid sessionId, AnswerQuestionRequest answer);

    Task<SessionScoreResponse> FinishAsync(Guid sessionId);
}

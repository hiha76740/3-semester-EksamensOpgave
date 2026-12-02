using GameService.ApplicationLib.Repositories;
using GameService.ApplicationLib.Services;
using GameService.DomainLib.Entities.Quizzes;
using GameService.FacadeLib.Commands.DTOs.Quizzes;
using GameService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.Logging;
using VidensVejen.SharedKernelLib.Exceptions;

namespace GameService.ApplicationLib.Handlers;

/// <summary>
/// Deletes the quiz.
/// </summary>
/// <param name="repo">
/// The repo used by the operation.
/// </param>
/// <param name="exhibitionService">
/// The exhibition service used by the operation.
/// </param>
/// <param name="logger">
/// The logger used to record activity and failures.
/// </param>
public class DeleteQuizHandler(
    IQuizRepository repo,
    IExhibitionService exhibitionService,
    ILogger<DeleteQuizHandler> logger
    ) : IDeleteQuizHandler
{
    async Task IDeleteQuizHandler.HandleAsync(DeleteQuizCommand command)
    {
        try
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Beginning deletion of draft {DraftId}", command.DraftId);

            var quizId = new QuizId(command.DraftId);

            var inUse = await exhibitionService.QuizInUseAsync(quizId);

            if (inUse == true)
                throw new InvalidOperationException("Deletion aborted, quiz is in use");

            var quiz = await repo.GetQuizByIdAsync(quizId)
                ?? throw new NotFoundException("Quiz was not found");

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Deleting quiz {QuizId} from auth database", quiz.Id.Value);

            repo.SetOriginalRowVersion(quiz, command.RowVersion);


            repo.Delete(quiz);

            await repo.SaveAsync();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Quiz {Id} was deleted from auth database successfully", quiz.Id.Value);

        }
        catch (Exception ex)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.LogError("Error {ErrorMessage}", ex.Message);

                if (ex.InnerException != null)
                    logger.LogError("InnerException Error {Error}", ex.InnerException.Message);
            }

            throw;
        }
    }
}

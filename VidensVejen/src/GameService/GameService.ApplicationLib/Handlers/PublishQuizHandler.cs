using System.Data;
using GameService.ApplicationLib.Mappers;
using GameService.ApplicationLib.Repositories;
using GameService.DomainLib.Entities.Drafts;
using GameService.DomainLib.Entities.Quizzes;
using GameService.FacadeLib.Commands.DTOs.Quizzes;
using GameService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.Logging;
using VidensVejen.BuildingBlocksLib.UnitOfWork;
using VidensVejen.SharedKernelLib.Exceptions;

namespace GameService.ApplicationLib.Handlers;

/// <summary>
/// Publishes the quiz from the submitted draft content.
/// </summary>
/// <param name="draftRepo">
/// The repository used to retrieve and persist draft data.
/// </param>
/// <param name="quizRepo">
/// The repository used to retrieve and persist quiz data.
/// </param>
/// <param name="unitOfWork">
/// The unit of work used to coordinate persistence and transactions.
/// </param>
/// <param name="logger">
/// The logger used to record activity and failures.
/// </param>
public class PublishQuizHandler(
    IQuizDraftRepository draftRepo,
    IQuizRepository quizRepo,
    IUnitOfWork unitOfWork,
    ILogger<PublishQuizHandler> logger
    ) : IPublishQuizHandler
{
    async Task<Guid> IPublishQuizHandler.HandleAsync(PublishQuizCommand command)
    {
        unitOfWork.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Beginning to create quiz from draft {DraftId}", command.DraftId);

            var id = new QuizDraftId(command.DraftId);

            var draft = await draftRepo.GetDraftByIdAsync(id)
                ?? throw new NotFoundException("Quiz draft was not found");

            var quiz = Quiz.Create(
                command.Title,
                command.TitleEn,
                command.ExhibitionId,
                command.QuizLayout,
                command.EndMessage,
                command.EndMessageEn,
                command.Questions.AsNewQuestions(),
                command.Instruction,
                command.InstructionEn);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Quiz created with id: {QuizId}", quiz.Id.Value);

            await quizRepo.AddAsync(quiz);

            draftRepo.SetOriginalRowVersion(draft, command.DraftRowVersion);

            draftRepo.Delete(draft);

            await unitOfWork.SaveChangesAsync();
            unitOfWork.Commit();

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Quiz {QuizId} saved in database and draft {DraftId} deleted from database", quiz.Id.Value, command.DraftId);

            return quiz.Id.Value;
        }
        catch (Exception ex)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.LogError("Error {ErrorMessage}", ex.Message);

                if (ex.InnerException != null)
                    logger.LogError("InnerException Error {Error}", ex.InnerException.Message);
            }

            unitOfWork.Rollback();
            throw;
        }
    }
}

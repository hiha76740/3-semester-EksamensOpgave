using GameService.DomainLib.Entities.Quizzes;
using GameService.DomainLib.ValueObjects;
using GameService.FacadeLib.Queries.DTOs.Quizzes;
using GameService.FacadeLib.Queries.Interfaces;
using GameService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GameService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Projects quiz data from the database for read operations.
/// </summary>
/// <param name="db">
/// The database context used to query and persist entities.
/// </param>
public class QuizQueryHandlerIMPL(GameDbContext db) : IQuizQueries
{
    async Task<IReadOnlyList<QuizDto>> IQuizQueries.GetAllPublishedQuizzes()
    {
        return await db.Quizzes
            .AsNoTracking()
            .Select(q => new QuizDto(
            q.Id.Value,
            q.Title,
            q.TitleEn,
            q.ExhibitionId.Value,
            q.QuizLayout,
            q.EndMessage,
            q.EndMessageEn,
            q.Questions
            .Select(
                q => new QuestionDto(
                    q.Id.Value,
                    q.Text,
                    q.TextEn,
                    q.Choices
                    .Select(
                        c => new ChoiceDto(
                            c.Text,
                            c.TextEn,
                            c.IsCorrect,
                            c.Feedback,
                            c.FeedbackEn))
                    .ToList()))
            .ToList(),
            q.Instruction,
            q.InstructionEn,
            q.RowVersion
            ))
            .ToListAsync();
    }

    async Task<QuizDto?> IQuizQueries.GetQuizByIdAsync(Guid id)
    {
        var quizKey = new QuizId(id);

        return await db.Quizzes
            .AsNoTracking()
            .Where(q => q.Id == quizKey)
            .Select(q => new QuizDto(
            q.Id.Value,
            q.Title,
            q.TitleEn,
            q.ExhibitionId.Value,
            q.QuizLayout,
            q.EndMessage,
            q.EndMessageEn,
            q.Questions
            .Select(
                q => new QuestionDto(
                    q.Id.Value,
                    q.Text,
                    q.TextEn,
                    q.Choices
                    .Select(
                        c => new ChoiceDto(
                            c.Text,
                            c.TextEn,
                            c.IsCorrect,
                            c.Feedback,
                            c.FeedbackEn))
                    .ToList()))
            .ToList(),
            q.Instruction,
            q.InstructionEn,
            q.RowVersion
            ))
            .FirstOrDefaultAsync();
    }

    async Task<List<QuizDto>> IQuizQueries.GetQuizzesByExhibitionAsync(Guid exhibitionId)
    {
        var exhibitionKey = new ExhibitionId(exhibitionId);

        return await db.Quizzes
            .AsNoTracking()
            .Where(q => q.ExhibitionId == exhibitionKey)
            .Select(q => new QuizDto(
            q.Id.Value,
            q.Title,
            q.TitleEn,
            q.ExhibitionId.Value,
            q.QuizLayout,
            q.EndMessage,
            q.EndMessageEn,
            q.Questions
            .Select(
                q => new QuestionDto(
                    q.Id.Value,
                    q.Text,
                    q.TextEn,
                    q.Choices
                    .Select(
                        c => new ChoiceDto(
                            c.Text,
                            c.TextEn,
                            c.IsCorrect,
                            c.Feedback,
                            c.FeedbackEn))
                    .ToList()))
            .ToList(),
            q.Instruction,
            q.InstructionEn,
            q.RowVersion
            ))
            .ToListAsync();
    }
}

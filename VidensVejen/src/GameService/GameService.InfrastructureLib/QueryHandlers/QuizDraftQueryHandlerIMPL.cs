using GameService.DomainLib.Entities.Drafts;
using GameService.FacadeLib.Queries.DTOs.Drafts;
using GameService.FacadeLib.Queries.Interfaces;
using GameService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GameService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Projects quiz draft data from the database for read operations.
/// </summary>
/// <param name="db">
/// The database context used to query and persist entities.
/// </param>
public class QuizDraftQueryHandlerIMPL(GameDbContext db) : IQuizDraftQueries
{
    async Task<QuizDraftDto?> IQuizDraftQueries.GetQuizDraftByIdAsync(Guid id)
    {
        var draftKey = new QuizDraftId(id);

        return await db.QuizDrafts
            .AsNoTracking()
            .Where(d => d.Id == draftKey)
            .Select(d => new QuizDraftDto(
                d.Id.Value,
                d.Title,
                d.TitleEn,
                d.ExhibitionId!.Value,
                d.QuizLayout,
                d.EndMessage,
                d.EndMessageEn,
                d.Questions
                    .Select(q => new QuestionDraftDto(
                        q.Id.Value,
                        q.Text,
                        q.TextEn,
                        q.Choices
                            .Select(c => new ChoiceDraftDto(
                                c.Text,
                                c.TextEn,
                                c.IsCorrect,
                                c.Feedback,
                                c.FeedbackEn
                                ))
                            .ToList()))
                    .ToList(),
                d.Instruction,
                d.InstructionEn,
                d.RowVersion
                ))
            .FirstOrDefaultAsync();
    }

    async Task<List<QuizDraftDto>> IQuizDraftQueries.GetQuizDraftsAsync()
    {
        return await db.QuizDrafts
            .AsNoTracking()
            .Select(d => new QuizDraftDto(
                d.Id.Value,
                d.Title,
                d.TitleEn,
                d.ExhibitionId!.Value,
                d.QuizLayout,
                d.EndMessage,
                d.EndMessageEn,
                d.Questions
                    .Select(q => new QuestionDraftDto(
                        q.Id.Value,
                        q.Text,
                        q.TextEn,
                        q.Choices
                            .Select(c => new ChoiceDraftDto(
                                c.Text,
                                c.TextEn,
                                c.IsCorrect,
                                c.Feedback,
                                c.FeedbackEn
                                ))
                            .ToList()))
                    .ToList(),
                d.Instruction,
                d.InstructionEn,
                d.RowVersion
                ))
            .ToListAsync();
    }
}

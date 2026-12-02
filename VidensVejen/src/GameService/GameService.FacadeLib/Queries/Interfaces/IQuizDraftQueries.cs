using GameService.FacadeLib.Queries.DTOs.Drafts;

namespace GameService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Defines read operations for quiz draft.
/// </summary>
public interface IQuizDraftQueries
{
    /// <summary>
    /// Retrieves the requested quiz draft by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get quiz draft by id.
    /// </param>
    /// <returns>
    /// The resulting quiz draft, or null if no result is available.
    /// </returns>
    Task<QuizDraftDto?> GetQuizDraftByIdAsync(Guid id);

    /// <summary>
    /// Retrieves the requested quiz drafts.
    /// </summary>
    /// <returns>
    /// The matching quiz draft entries.
    /// </returns>
    Task<List<QuizDraftDto>> GetQuizDraftsAsync();
}

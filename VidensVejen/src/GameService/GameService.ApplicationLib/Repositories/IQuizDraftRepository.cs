using GameService.DomainLib.Entities.Drafts;

namespace GameService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for quiz draft.
/// </summary>
public interface IQuizDraftRepository
{
    /// <summary>
    /// Adds the quiz draft to the store.
    /// </summary>
    /// <param name="draft">
    /// The draft used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task AddAsync(QuizDraft draft);

    /// <summary>
    /// Retrieves the requested draft by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get draft by id.
    /// </param>
    /// <returns>
    /// The resulting quiz draft, or null if no result is available.
    /// </returns>
    Task<QuizDraft?> GetDraftByIdAsync(QuizDraftId id);

    /// <summary>
    /// Removes the quiz draft from the store.
    /// </summary>
    /// <param name="draft">
    /// The draft used by the operation.
    /// </param>
    void Delete(QuizDraft draft);

    /// <summary>
    /// Persists the pending changes.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task SaveAsync();

    /// <summary>
    /// Sets the expected version used to detect concurrent updates.
    /// </summary>
    /// <param name="draft">
    /// The draft used by the operation.
    /// </param>
    /// <param name="rowVersion">
    /// The concurrency version used to detect a change since the record was read.
    /// </param>
    void SetOriginalRowVersion(QuizDraft draft, byte[] rowVersion);
}

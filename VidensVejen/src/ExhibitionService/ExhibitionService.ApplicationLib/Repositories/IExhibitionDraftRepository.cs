using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Drafts;

namespace ExhibitionService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for exhibition draft.
/// </summary>
public interface IExhibitionDraftRepository
{
    /// <summary>
    /// Adds the exhibition draft to the store.
    /// </summary>
    /// <param name="exhibitionDraft">
    /// The exhibition draft used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task AddAsync(ExhibitionDraft exhibitionDraft);

    /// <summary>
    /// Retrieves the requested exhibition draft by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get exhibition draft by id.
    /// </param>
    /// <returns>
    /// The resulting exhibition draft, or null if no result is available.
    /// </returns>
    Task<ExhibitionDraft?> GetExhibitionDraftByIdAsync(ExhibitionDraftId id);

    /// <summary>
    /// Removes the exhibition draft from the store.
    /// </summary>
    /// <param name="exhibitionDraft">
    /// The exhibition draft used by the operation.
    /// </param>
    void Delete(ExhibitionDraft exhibitionDraft);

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
    /// <param name="exhibitionDraft">
    /// The exhibition draft used by the operation.
    /// </param>
    /// <param name="originalRowVersion">
    /// The version originally read by the caller, used for the concurrency check.
    /// </param>
    void SetOriginalRowVersion(ExhibitionDraft exhibitionDraft, byte[] originalRowVersion);
}

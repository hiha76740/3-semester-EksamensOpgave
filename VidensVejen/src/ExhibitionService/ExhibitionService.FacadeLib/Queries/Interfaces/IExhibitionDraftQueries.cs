using ExhibitionService.FacadeLib.Queries.DTOs.Drafts;

namespace ExhibitionService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Defines read operations for exhibition draft.
/// </summary>
public interface IExhibitionDraftQueries
{
    /// <summary>
    /// Retrieves the requested exhibition draft by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get exhibition draft by id.
    /// </param>
    /// <returns>
    /// The resulting exhibition draft, or null if no result is available.
    /// </returns>
    Task<ExhibitionDraftDto?> GetExhibitionDraftByIdAsync(Guid id);

    /// <summary>
    /// Retrieves all exhibition drafts for the request.
    /// </summary>
    /// <returns>
    /// The matching exhibition draft entries.
    /// </returns>
    Task<IReadOnlyList<ExhibitionDraftDto>> GetAllExhibitionDrafts();
}

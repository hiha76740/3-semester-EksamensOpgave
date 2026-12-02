using VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;
using VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;

namespace VidensVejen.Web.ServicesInterfaces;

/// <summary>
/// Defines the operations for i exhibition draft service.
/// </summary>
public interface IExhibitionDraftService
{
    /// <summary>
    /// Gets the exhibition drafts for the overview.
    /// </summary>
    Task<IReadOnlyList<ExhibitionDraftResponse>> GetDraftsAsync();

    /// <summary>
    /// Deletes the specified exhibition draft.
    /// </summary>
    Task DeleteDraftAsync(Guid draftId, DeleteExhibitionDraftRequest deleteRequest);

    /// <summary>
    /// Creates an empty exhibition draft and returns its identifier.
    /// </summary>
    Task<Guid> CreateDraftAsync();

    /// <summary>
    /// Saves a new edit draft with its original exhibition reference.
    /// </summary>
    Task<CreatedExhibitionRevisionResponse> CreateRevisionDraftAsync(Guid exhibitionId, UpdateExhibitionDraftRequest draft);

    /// <summary>
    /// Gets an existing exhibition draft.
    /// </summary>
    Task<ExhibitionDraftResponse> GetDraftAsync(Guid draftId);

    /// <summary>
    /// Replaces all saved fields of the specified draft.
    /// </summary>
    Task<UpdateExhibitionDraftResponse> SaveDraftAsync(Guid draftId, UpdateExhibitionDraftRequest draft);
}

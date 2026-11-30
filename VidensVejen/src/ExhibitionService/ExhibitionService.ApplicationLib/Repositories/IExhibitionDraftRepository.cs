using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Drafts;

namespace ExhibitionService.ApplicationLib.Repositories;

/// <summary>
/// 
/// </summary>
public interface IExhibitionDraftRepository
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="exhibitionDraft"></param>
    /// <returns></returns>
    Task AddAsync(ExhibitionDraft exhibitionDraft);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<ExhibitionDraft?> GetExhibitionDraftByIdAsync(ExhibitionDraftId id);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="exhibitionDraft"></param>
    void Delete(ExhibitionDraft exhibitionDraft);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    Task SaveAsync();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="exhibitionDraft"></param>
    /// <param name="originalRowVersion"></param>
    /// <returns></returns>
    void SetOriginalRowVersion(ExhibitionDraft exhibitionDraft, byte[] originalRowVersion);
}

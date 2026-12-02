using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;
using ExhibitionService.FacadeLib.Queries.DTOs.Drafts;

namespace ExhibitionService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Creates an empty exhibition draft and returns its identifier.
/// </summary>
public interface ICreateExhibitionDraftHandler
{
    /// <summary>
    /// Creates an empty exhibition draft and returns its identifier.
    /// </summary>
    /// <returns>
    /// The identifier returned by the operation.
    /// </returns>
    Task<Guid> HandleAsync();

    /// <summary>
    /// Saves the initial content of a draft linked to a published exhibition.
    /// </summary>
    Task<RevisionDto> CreateRevisionAsync(UpdateExhibitionDraftCommand command);
}

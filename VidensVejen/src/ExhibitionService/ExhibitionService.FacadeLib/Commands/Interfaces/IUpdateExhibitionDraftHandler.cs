using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

namespace ExhibitionService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Updates the exhibition draft.
/// </summary>
public interface IUpdateExhibitionDraftHandler
{
    /// <summary>
    /// Updates the exhibition draft.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// The result of the operation.
    /// </returns>
    Task<byte[]> HandleAsync(UpdateExhibitionDraftCommand command);
}

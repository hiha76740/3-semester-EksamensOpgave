using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

namespace ExhibitionService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Deletes the exhibition draft.
/// </summary>
public interface IDeleteExhibitionDraftHandler
{
    /// <summary>
    /// Deletes the exhibition draft.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(DeleteExhibitionDraftCommand command);
}

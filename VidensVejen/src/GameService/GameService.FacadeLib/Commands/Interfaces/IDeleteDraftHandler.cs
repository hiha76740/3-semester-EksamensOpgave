using GameService.FacadeLib.Commands.DTOs.Drafts;

namespace GameService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Deletes the draft.
/// </summary>
public interface IDeleteDraftHandler
{
    /// <summary>
    /// Deletes the draft.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(DeleteQuizDraftCommand command);
}

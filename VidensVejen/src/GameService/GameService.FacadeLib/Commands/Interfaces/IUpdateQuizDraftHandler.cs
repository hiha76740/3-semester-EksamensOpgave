using GameService.FacadeLib.Commands.DTOs.Drafts;

namespace GameService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Updates the quiz draft.
/// </summary>
public interface IUpdateQuizDraftHandler
{
    /// <summary>
    /// Updates the quiz draft.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(UpdateQuizDraftCommand command);
}

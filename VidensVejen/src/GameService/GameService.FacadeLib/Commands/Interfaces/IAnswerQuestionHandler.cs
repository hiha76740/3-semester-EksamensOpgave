using GameService.FacadeLib.Commands.DTOs.Sessions;
using GameService.FacadeLib.Queries.DTOs.Sessions;

namespace GameService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Records the selected choice and returns feedback for the question.
/// </summary>
public interface IAnswerQuestionHandler
{
    /// <summary>
    /// Records the selected choice and returns feedback for the question.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// The resulting answer result.
    /// </returns>
    Task<AnswerResultDto> HandleAsync(AnswerQuestionCommand command);
}

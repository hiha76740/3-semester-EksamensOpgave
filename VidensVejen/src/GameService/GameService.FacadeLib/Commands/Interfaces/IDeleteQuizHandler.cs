using GameService.FacadeLib.Commands.DTOs.Quizzes;

namespace GameService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Deletes the quiz.
/// </summary>
public interface IDeleteQuizHandler
{
    /// <summary>
    /// Deletes the quiz.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(DeleteQuizCommand command);
}

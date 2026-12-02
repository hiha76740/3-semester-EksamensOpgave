using GameService.FacadeLib.Commands.DTOs.Quizzes;

namespace GameService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Publishes the quiz from the submitted draft content.
/// </summary>
public interface IPublishQuizHandler
{
    /// <summary>
    /// Publishes the quiz from the submitted draft content.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// The identifier returned by the operation.
    /// </returns>
    Task<Guid> HandleAsync(PublishQuizCommand command);
}

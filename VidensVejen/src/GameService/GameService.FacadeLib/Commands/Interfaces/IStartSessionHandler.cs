using GameService.FacadeLib.Queries.DTOs.Sessions;

namespace GameService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Starts a session for the published quiz and returns the playable questions.
/// </summary>
public interface IStartSessionHandler
{
    /// <summary>
    /// Starts a session for the published quiz and returns the playable questions.
    /// </summary>
    /// <param name="quizId">
    /// The identifier of the associated quiz.
    /// </param>
    /// <returns>
    /// The resulting start session.
    /// </returns>
    Task<StartSessionDto> HandleAsync(Guid quizId);
}

using GameService.FacadeLib.Queries.DTOs.Sessions;

namespace GameService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Completes the quiz session and returns the final score.
/// </summary>
public interface IFinishSessionHandler
{
    /// <summary>
    /// Completes the quiz session and returns the final score.
    /// </summary>
    /// <param name="sessionId">
    /// The identifier of the associated session.
    /// </param>
    /// <returns>
    /// The resulting session score.
    /// </returns>
    Task<SessionScoreDto> HandleAsync(Guid sessionId);
}

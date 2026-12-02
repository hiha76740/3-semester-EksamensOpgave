namespace GameService.FacadeLib.Queries.DTOs.Sessions;

/// <summary>
/// Carries start session data between application layers.
/// </summary>
/// <param name="SessionId">
/// The identifier of the associated session.
/// </param>
/// <param name="Quiz">
/// The quiz used by the operation.
/// </param>
public record StartSessionDto(
    Guid SessionId,
    PlayQuizDto Quiz
    );

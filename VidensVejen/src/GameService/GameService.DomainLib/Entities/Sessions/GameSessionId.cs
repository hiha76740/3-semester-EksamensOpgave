namespace GameService.DomainLib.Entities.Sessions;

/// <summary>
/// Represents the strongly typed identifier of a quiz session.
/// </summary>
/// <param name="Value">
/// The underlying value of the game session id.
/// </param>
public record GameSessionId(Guid Value);

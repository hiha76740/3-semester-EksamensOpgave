namespace StatisticsService.DomainLib.Entities;

/// <summary>
/// Represents the strongly typed identifier of a completed quiz result.
/// </summary>
/// <param name="Value">
/// The underlying value of the game result id.
/// </param>
public record GameResultId(Guid Value);

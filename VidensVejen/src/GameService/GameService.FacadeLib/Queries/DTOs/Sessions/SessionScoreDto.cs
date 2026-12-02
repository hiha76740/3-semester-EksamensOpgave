namespace GameService.FacadeLib.Queries.DTOs.Sessions;

/// <summary>
/// Carries session score data between application layers.
/// </summary>
/// <param name="CorrectCount">
/// The correct count used by the operation.
/// </param>
/// <param name="TotalCount">
/// The total count used by the operation.
/// </param>
/// <param name="Percentage">
/// The percentage used by the operation.
/// </param>
public record SessionScoreDto(
    int CorrectCount,
    int TotalCount,
    int Percentage
    );

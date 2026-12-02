namespace GameService.DomainLib.ValueObjects;

/// <summary>
/// Represents the final score for a completed quiz session.
/// </summary>
/// <param name="CorrectCount">
/// The correct count used by the operation.
/// </param>
/// <param name="TotalCount">
/// The total count used by the operation.
/// </param>
public record SessionScore(int CorrectCount, int TotalCount)
{
    /// <summary>
    /// The score expressed as a whole percentage.
    /// </summary>
    public int Percentage => TotalCount == 0 ? 0 : (int)Math.Round(100.0 * CorrectCount / TotalCount, MidpointRounding.AwayFromZero);
}

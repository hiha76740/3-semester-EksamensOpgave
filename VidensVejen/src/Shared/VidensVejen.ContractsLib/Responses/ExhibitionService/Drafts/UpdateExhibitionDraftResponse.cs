namespace VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;

/// <summary>
/// Returns the new concurrency version after an exhibition draft is saved.
/// </summary>
/// <param name="RowVersion">
/// The saved draft version, encoded as Base64 in JSON.
/// </param>
/// <example>
/// {
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record UpdateExhibitionDraftResponse(
    byte[] RowVersion
    )
{
    /// <summary>
    /// Gets or initializes the row version used for optimistic concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

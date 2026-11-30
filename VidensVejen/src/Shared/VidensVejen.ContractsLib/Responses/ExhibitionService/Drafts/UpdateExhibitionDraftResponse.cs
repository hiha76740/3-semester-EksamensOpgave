namespace VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;

/// <summary>
/// Represents the response returned after updating an exhibition draft.
/// </summary>
/// <param name="RowVersion">
/// The row version used for optimistic concurrency control.
/// </param>
public record UpdateExhibitionDraftResponse(
    byte[] RowVersion
    )
{
    /// <summary>
    /// Gets or initializes the row version used for optimistic concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

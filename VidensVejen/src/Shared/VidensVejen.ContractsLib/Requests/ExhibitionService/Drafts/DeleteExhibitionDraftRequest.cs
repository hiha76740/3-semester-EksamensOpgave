namespace VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;

/// <summary>
/// Supplies the expected version when deleting an exhibition draft.
/// </summary>
/// <param name="RowVersion">
/// The version of the exhibition draft returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record DeleteExhibitionDraftRequest(byte[] RowVersion)
{
    /// <summary>
    /// The current draft version when saving, or the current published exhibition version when creating a revision. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

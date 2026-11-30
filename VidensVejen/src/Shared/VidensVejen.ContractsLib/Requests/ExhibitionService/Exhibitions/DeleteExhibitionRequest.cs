namespace VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;

/// <summary>
/// Supplies the expected version when deleting a published exhibition.
/// </summary>
/// <param name="RowVersion">
/// The version of the published exhibition returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record DeleteExhibitionRequest(byte[] RowVersion)
{
    /// <summary>
    /// The version of the exhibition draft used when publishing a revision. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

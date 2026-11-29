namespace VidensVejen.ContractsLib.Requests.ImageService;

/// <summary>
/// Supplies the expected version when deleting a stored image.
/// </summary>
/// <param name="RowVersion">
/// The version of the image returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record DeleteImageRequest(byte[] RowVersion)
{
    /// <summary>
    /// The version of the image returned by the API, used for optimistic concurrency. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

namespace VidensVejen.ContractsLib.Responses.ImageService;

/// <summary>
/// Returns the public URL for a stored image.
/// </summary>
/// <param name="Url">
/// The image URL, returned as a relative path when no public base URL is configured.
/// </param>
/// <example>
/// {
///     "url": "/images/themes/123e4567e89b42d3a456426614174004.png"
/// }
/// </example>
public record ImageUrlResponse(
    string Url
    )
{
    /// <summary>
    /// The image URL, returned as a relative path when no public base URL is configured.
    /// </summary>
    public string Url { get; init; } = Url;
}

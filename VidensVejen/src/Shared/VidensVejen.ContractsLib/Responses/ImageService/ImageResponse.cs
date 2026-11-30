namespace VidensVejen.ContractsLib.Responses.ImageService;

/// <summary>
/// Returns the metadata and public URL for a stored image.
/// </summary>
/// <param name="Id">
/// The identifier of the image.
/// </param>
/// <param name="StorageKey">
/// The key used to locate the image file without its extension.
/// </param>
/// <param name="Extension">
/// The stored image file extension, including the leading dot.
/// </param>
/// <param name="RowVersion">
/// The current version of the image, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <param name="Url">
/// The image URL, returned as a relative path when no public base URL is configured.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174004",
///     "storageKey": "123e4567e89b42d3a456426614174004",
///     "extension": ".png",
///     "rowVersion": "AAAAAAAAB9E=",
///     "url": "/images/themes/123e4567e89b42d3a456426614174004.png"
/// }
/// </example>
public record ImageResponse(
    Guid Id,
    string StorageKey,
    string Extension,
    byte[] RowVersion,
    string Url
    );

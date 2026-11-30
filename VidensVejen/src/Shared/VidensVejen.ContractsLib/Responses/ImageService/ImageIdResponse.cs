namespace VidensVejen.ContractsLib.Responses.ImageService;

/// <summary>
/// Identifies an uploaded image.
/// </summary>
/// <param name="ImageId">
/// The identifier of the uploaded image.
/// </param>
/// <example>
/// {
///     "imageId": "123e4567-e89b-42d3-a456-426614174004"
/// }
/// </example>
public record ImageIdResponse(
    Guid ImageId
    )
{
    /// <summary>
    /// The identifier of the uploaded image.
    /// </summary>
    public Guid ImageId { get; init; } = ImageId;
}

using ExhibitionService.DomainLib.ValueObjects.ServiceIds;

namespace ExhibitionService.ApplicationLib.Services;

/// <summary>
/// Defines operations for image lookup and management.
/// </summary>
public interface IImageService
{
    /// <summary>
    /// Checks whether the image exists.
    /// </summary>
    /// <param name="imageId">
    /// The identifier of the associated image.
    /// </param>
    /// <returns>
    /// True if the image exists; otherwise, false.
    /// </returns>
    Task<bool> ExistsAsync(ImageId imageId);
}

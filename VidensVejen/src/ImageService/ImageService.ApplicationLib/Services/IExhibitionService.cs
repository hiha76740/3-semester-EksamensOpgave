using ImageService.DomainLib.Entities;

namespace ImageService.ApplicationLib.Services;

/// <summary>
/// Defines operations for exhibition and exhibition draft management.
/// </summary>
public interface IExhibitionService
{
    /// <summary>
    /// Checks whether the image is referenced by an exhibition.
    /// </summary>
    /// <param name="imageId">
    /// The identifier of the associated image.
    /// </param>
    /// <returns>
    /// True if the image is referenced by an exhibition; otherwise, false.
    /// </returns>
    Task<bool> ImageInUseAsync(ImageId imageId);
}

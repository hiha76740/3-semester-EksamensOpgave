using ImageService.FacadeLib.Queries.DTOs;

namespace ImageService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Defines read operations for image.
/// </summary>
public interface IImageQueries
{
    /// <summary>
    /// Checks whether the image exists.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for check if exists.
    /// </param>
    /// <returns>
    /// True if the image exists; otherwise, false.
    /// </returns>
    Task<bool> CheckIfExistsAsync(Guid id);

    /// <summary>
    /// Retrieves the available image records.
    /// </summary>
    /// <returns>
    /// The matching image entries.
    /// </returns>
    Task<IReadOnlyList<ImageDto>> GetAllAsync();

    /// <summary>
    /// Looks up the storage key and extension used to form the image URL.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get image url components by id.
    /// </param>
    /// <returns>
    /// The resulting image url components, or null if no result is available.
    /// </returns>
    Task<ImageUrlComponentsDto?> GetImageUrlComponentsById(Guid id);
}

using ImageService.DomainLib.Entities;

namespace ImageService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for image.
/// </summary>
public interface IImageRepository
{
    /// <summary>
    /// Adds the image to the store.
    /// </summary>
    /// <param name="image">
    /// The image used by the operation.
    /// </param>
    /// <param name="cancellationToken">
    /// The token used to cancel the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task AddAsync(Image image, CancellationToken cancellationToken);

    /// <summary>
    /// Removes the image from the store.
    /// </summary>
    /// <param name="image">
    /// The image used by the operation.
    /// </param>
    void Delete(Image image);

    /// <summary>
    /// Retrieves the requested image by id.
    /// </summary>
    /// <param name="imageId">
    /// The identifier of the associated image.
    /// </param>
    /// <returns>
    /// The resulting image, or null if no result is available.
    /// </returns>
    Task<Image?> GetImageByIdAsync(ImageId imageId);

    /// <summary>
    /// Persists the pending changes.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task SaveAsync();

    /// <summary>
    /// Sets the expected version used to detect concurrent updates.
    /// </summary>
    /// <param name="image">
    /// The image used by the operation.
    /// </param>
    /// <param name="rowVersion">
    /// The concurrency version used to detect a change since the record was read.
    /// </param>
    void SetOriginalRowVersion(Image image, byte[] rowVersion);
}

namespace ImageService.ApplicationLib.Storages;

/// <summary>
/// Defines operations for saving and deleting image files.
/// </summary>
public interface IImageStorage
{
    /// <summary>
    /// Deletes the .
    /// </summary>
    /// <param name="storageKey">
    /// The storage key used by the operation.
    /// </param>
    /// <param name="extension">
    /// The extension used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task DeleteAsync(string storageKey, string extension);

    /// <summary>
    /// Persists the pending changes.
    /// </summary>
    /// <param name="storageKey">
    /// The storage key used by the operation.
    /// </param>
    /// <param name="content">
    /// The serialized integration event payload.
    /// </param>
    /// <param name="extension">
    /// The extension used by the operation.
    /// </param>
    /// <param name="cancellationToken">
    /// The token used to cancel the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task SaveAsync(string storageKey, Stream content, string extension, CancellationToken cancellationToken);
}

using VidensVejen.SharedKernelLib.Exceptions;

namespace ImageService.DomainLib.Entities;

/// <summary>
/// Represents the metadata for a stored exhibition image.
/// </summary>
public class Image
{
    /// <summary>
    /// The unique identifier of this image.
    /// </summary>
    public ImageId Id { get; init; } = null!;

    /// <summary>
    /// The key used to locate the image in storage.
    /// </summary>
    public string StorageKey { get; init; } = string.Empty;

    /// <summary>
    /// The file extension associated with the image.
    /// </summary>
    public string Extension { get; set; } = string.Empty;


    /// <summary>
    /// The concurrency version used to detect changes since the record was loaded.
    /// </summary>
    public byte[] RowVersion { get; private set; } = [];


    /// <summary>
    /// Creates a image from the supplied values.
    /// </summary>
    /// <param name="extension">
    /// The extension used by the operation.
    /// </param>
    /// <returns>
    /// The resulting image.
    /// </returns>
    /// <exception cref="DomainException">
    /// The image extension is unsupported.
    /// </exception>
    public static Image Create(string extension)
    {
        if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
        {
            throw new DomainException("Only jpg- and png-image files are allowed");
        }

        var image = new Image(extension);

        return image;
    }


    private Image(string extension)
    {
        Id = new ImageId(Guid.NewGuid());
        StorageKey = $"{Id.Value:N}";
        Extension = extension;
    }

    // EF Constructor
    private Image() { }
}

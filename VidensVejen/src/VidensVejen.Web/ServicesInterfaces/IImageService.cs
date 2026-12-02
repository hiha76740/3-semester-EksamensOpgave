using System.Net;
using Microsoft.AspNetCore.Components.Forms;
using VidensVejen.ContractsLib.Requests.ImageService;
using VidensVejen.ContractsLib.Responses.ImageService;

namespace VidensVejen.Web.ServicesInterfaces;

/// <summary>
/// Defines operations for image lookup and management.
/// </summary>
public interface IImageService
{
    /// <summary>
    /// Stores the uploaded image and returns its identifier.
    /// </summary>
    /// <param name="file">
    /// The file used by the operation.
    /// </param>
    /// <param name="maxFileSize">
    /// The max file size used by the operation.
    /// </param>
    /// <returns>
    /// The resulting image id response.
    /// </returns>
    Task<ImageIdResponse> UploadImage(IBrowserFile file, long maxFileSize);


    /// <summary>
    /// Gets the display URL for a saved image.
    /// </summary>
    Task<string> GetUrlAsync(Guid id);

    /// <summary>
    /// Gets the images available in the media library.
    /// </summary>
    /// <returns>
    /// The registered images and their display URLs.
    /// </returns>
    Task<IReadOnlyList<ImageResponse>> GetAllAsync();

    /// <summary>
    /// Deletes an image using its current row version.
    /// </summary>
    /// <param name="id">
    /// The image identifier.
    /// </param>
    /// <param name="deletion">
    /// The row version received with the image.
    /// </param>
    /// <returns>
    /// The status code and whether the image is still in use.
    /// </returns>
    Task<(HttpStatusCode Status, bool InUse)> DeleteAsync(Guid id, DeleteImageRequest deletion);

}

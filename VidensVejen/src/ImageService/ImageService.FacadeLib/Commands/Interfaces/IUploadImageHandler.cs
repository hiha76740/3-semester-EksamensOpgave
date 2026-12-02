using ImageService.FacadeLib.Commands.DTOs;

namespace ImageService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Stores the uploaded image and returns its identifier.
/// </summary>
public interface IUploadImageHandler
{
    /// <summary>
    /// Stores the uploaded image and returns its identifier.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <param name="cancellationToken">
    /// The token used to cancel the operation.
    /// </param>
    /// <returns>
    /// The identifier returned by the operation.
    /// </returns>
    Task<Guid> HandleAsync(UploadImageCommand command, CancellationToken cancellationToken);
}

using ImageService.FacadeLib.Commands.DTOs;

namespace ImageService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Deletes the image.
/// </summary>
public interface IDeleteImageHandler
{
    /// <summary>
    /// Deletes the image.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(DeleteImageCommand command);
}

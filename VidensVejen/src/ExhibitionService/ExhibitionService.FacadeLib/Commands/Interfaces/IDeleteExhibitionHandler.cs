using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

namespace ExhibitionService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Deletes the exhibition.
/// </summary>
public interface IDeleteExhibitionHandler
{
    /// <summary>
    /// Deletes the exhibition.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(DeleteExhibitionCommand command);
}

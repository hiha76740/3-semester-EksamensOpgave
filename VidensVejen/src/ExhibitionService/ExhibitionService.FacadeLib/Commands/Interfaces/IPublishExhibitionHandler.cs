using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

namespace ExhibitionService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Publishes the submitted exhibition content.
/// </summary>
public interface IPublishExhibitionHandler
{
    /// <summary>
    /// Publishes the submitted exhibition content.
    /// </summary>
    /// <param name="command">
    /// The input command with the values for this operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task HandleAsync(PublishExhibitionCommand command);

    /// <summary>
    /// Publishes an edit draft over its source exhibition.
    /// </summary>
    Task PublishRevisionAsync(Guid draftId, PublishExhibitionCommand command);
}

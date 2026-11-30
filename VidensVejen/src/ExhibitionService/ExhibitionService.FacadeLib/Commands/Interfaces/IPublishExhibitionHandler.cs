using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

namespace ExhibitionService.FacadeLib.Commands.Interfaces;

/// <summary>
/// 
/// </summary>
public interface IPublishExhibitionHandler
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    Task HandleAsync(PublishExhibitionCommand command);

    /// <summary>
    /// Publishes an edit draft over its source exhibition.
    /// </summary>
    Task PublishRevisionAsync(Guid draftId, PublishExhibitionCommand command);
}

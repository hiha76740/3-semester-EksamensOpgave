using GameService.FacadeLib.Commands.DTOs.Quizzes;

namespace GameService.FacadeLib.Commands.Interfaces;

/// <summary>
/// 
/// </summary>
public interface IPublishQuizHandler
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    Task<Guid> HandleAsync(PublishQuizCommand command);
}

namespace GameService.FacadeLib.Commands.DTOs.Quizzes;

/// <summary>
/// 
/// </summary>
/// <param name="DraftId"></param>
/// <param name="RowVersion"></param>
public record DeleteQuizCommand(Guid DraftId, byte[] RowVersion);

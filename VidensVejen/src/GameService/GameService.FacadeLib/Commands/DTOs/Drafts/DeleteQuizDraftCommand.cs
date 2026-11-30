namespace GameService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="DraftId"></param>
/// <param name="RowVersion"></param>
public record DeleteQuizDraftCommand(Guid DraftId, byte[] RowVersion);

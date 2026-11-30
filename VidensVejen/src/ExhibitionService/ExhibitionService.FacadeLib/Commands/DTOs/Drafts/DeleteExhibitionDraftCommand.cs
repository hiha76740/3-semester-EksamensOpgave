namespace ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="ExhibitionDraftId"></param>
/// <param name="RowVersion"></param>
public record DeleteExhibitionDraftCommand(Guid ExhibitionDraftId, byte[] RowVersion);

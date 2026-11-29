namespace ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="ExhibtionName"></param>
/// <param name="ExhibitionNameEn"></param>
/// <param name="ThemeImageId"></param>
/// <param name="SubjectDrafts"></param>
/// <param name="RowVersion"></param>
public record UpdateExhibitionDraftCommand(
    Guid Id,
    string? ExhibtionName,
    string? ExhibitionNameEn,
    Guid? ThemeImageId,
    List<UpdateSubjectDraftCommand> SubjectDrafts,
    byte[] RowVersion
    );

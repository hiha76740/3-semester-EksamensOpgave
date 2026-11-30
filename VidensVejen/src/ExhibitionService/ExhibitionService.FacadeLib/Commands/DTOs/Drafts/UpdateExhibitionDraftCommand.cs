namespace ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="ExhibtionName"></param>
/// <param name="ExhibitionNameEn"></param>
/// <param name="MascotImageId"></param>
/// <param name="FrameImageId"></param>
/// <param name="FontKey"></param>
/// <param name="SubjectDrafts"></param>
/// <param name="RowVersion"></param>
public record UpdateExhibitionDraftCommand(
    Guid Id,
    string? ExhibtionName,
    string? ExhibitionNameEn,
    Guid? MascotImageId,
    Guid? FrameImageId,
    string FontKey,
    List<UpdateSubjectDraftCommand> SubjectDrafts,
    byte[] RowVersion
    );

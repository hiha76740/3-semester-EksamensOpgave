namespace ExhibitionService.FacadeLib.Queries.DTOs.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="Name"></param>
/// <param name="NameEn"></param>
/// <param name="MascotImageId"></param>
/// <param name="FrameImageId"></param>
/// <param name="FontKey"></param>
/// <param name="SourceExhibitionId"></param>
/// /// <param name="RowVersion"></param>
/// <param name="SubjectDrafts"></param>
public record ExhibitionDraftDto(
    Guid Id,
    string? Name,
    string? NameEn,
    Guid? MascotImageId,
    Guid? FrameImageId,
    string FontKey,
    Guid? SourceExhibitionId,
    byte[] RowVersion,
    IReadOnlyList<SubjectDraftDto> SubjectDrafts
    );

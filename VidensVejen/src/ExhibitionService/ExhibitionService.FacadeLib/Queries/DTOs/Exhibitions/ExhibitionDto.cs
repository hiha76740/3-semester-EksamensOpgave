namespace ExhibitionService.FacadeLib.Queries.DTOs.Exhibitions;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="Name"></param>
/// <param name="NameEn"></param>
/// <param name="Subjects"></param>
/// <param name="MascotImageId"></param>
/// <param name="FrameImageId"></param>
/// <param name="FontKey"></param>
/// <param name="RowVersion"></param>
public record ExhibitionDto(
    Guid Id,
    string Name,
    string NameEn,
    IReadOnlyList<SubjectDto> Subjects,
    Guid MascotImageId,
    Guid FrameImageId,
    string FontKey,
    byte[] RowVersion
    );

namespace ExhibitionService.FacadeLib.Queries.DTOs.Exhibitions;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="Name"></param>
/// <param name="NameEn"></param>
/// <param name="Subjects"></param>
/// <param name="ThemeImageId"></param>
/// <param name="RowVersion"></param>
public record ExhibitionDto(
    Guid Id,
    string Name,
    string NameEn,
    IReadOnlyList<SubjectDto> Subjects,
    Guid ThemeImageId,
    byte[] RowVersion
    );

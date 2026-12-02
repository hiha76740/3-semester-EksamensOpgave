namespace ExhibitionService.FacadeLib.Queries.DTOs.Exhibitions;

/// <summary>
/// Carries exhibition data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for exhibition.
/// </param>
/// <param name="Name">
/// The name in Danish.
/// </param>
/// <param name="NameEn">
/// The name in English.
/// </param>
/// <param name="Subjects">
/// The subjects supplied for this operation.
/// </param>
/// <param name="MascotImageId">
/// The ImageService identifier of the exhibition mascot image.
/// </param>
/// <param name="FrameImageId">
/// The ImageService identifier of the image shown around the exhibition content.
/// </param>
/// <param name="FontKey">
/// The configured font key, such as system for the default system font.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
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

namespace ExhibitionService.FacadeLib.Queries.DTOs.Drafts;

/// <summary>
/// Carries exhibition draft data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for exhibition draft.
/// </param>
/// <param name="Name">
/// The name in Danish.
/// </param>
/// <param name="NameEn">
/// The name in English.
/// </param>
/// <param name="MascotImageId">
/// The ImageService identifier of the exhibition mascot image. This can be null while the draft is incomplete.
/// </param>
/// <param name="FrameImageId">
/// The ImageService identifier of the image shown around the exhibition content. This can be null while the draft is incomplete.
/// </param>
/// <param name="FontKey">
/// The configured font key, such as system for the default system font.
/// </param>
/// <param name="SourceExhibitionId">
/// The identifier of the associated source exhibition.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
/// <param name="SubjectDrafts">
/// The subject drafts supplied for this operation.
/// </param>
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

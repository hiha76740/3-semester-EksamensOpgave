namespace ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// Carries the data needed for the update exhibition draft operation.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for update exhibition draft.
/// </param>
/// <param name="ExhibtionName">
/// The exhibtion name used by the operation.
/// </param>
/// <param name="ExhibitionNameEn">
/// The exhibition name en used by the operation.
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
/// <param name="SubjectDrafts">
/// The subject drafts supplied for this operation.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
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

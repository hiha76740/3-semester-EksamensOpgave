namespace ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

/// <summary>
/// Carries the data needed for the publish exhibition operation.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for publish exhibition.
/// </param>
/// <param name="ExhibtionName">
/// The exhibtion name used by the operation.
/// </param>
/// <param name="ExhibitionNameEn">
/// The exhibition name en used by the operation.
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
/// <param name="Subjects">
/// The subjects supplied for this operation.
/// </param>
/// <param name="DraftRowVersion">
/// The draft row version supplied for this operation.
/// </param>
public record PublishExhibitionCommand(
    Guid Id,
    string ExhibtionName,
    string ExhibitionNameEn,
    Guid MascotImageId,
    Guid FrameImageId,
    string FontKey,
    List<PublishSubjectCommand> Subjects,
    byte[] DraftRowVersion
    );

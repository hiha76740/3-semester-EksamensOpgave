using ExhibitionService.DomainLib.ValueObjects.ServiceIds;

namespace ExhibitionService.DomainLib.ValueObjects.Drafts;

/// <summary>
/// Stores the frame image, mascot image and font selections while an exhibition is being edited.
/// </summary>
/// <param name="MascotImage">
/// The mascot image used by the operation.
/// </param>
/// <param name="FrameImage">
/// The frame image used by the operation.
/// </param>
/// <param name="FontKey">
/// The configured font key, such as system for the default system font.
/// </param>
public record ExhibitionDraftTheme(
    ImageId? MascotImage,
    ImageId? FrameImage,
    string FontKey
    );

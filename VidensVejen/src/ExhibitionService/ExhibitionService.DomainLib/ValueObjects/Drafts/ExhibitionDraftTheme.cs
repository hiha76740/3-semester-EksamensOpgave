using ExhibitionService.DomainLib.ValueObjects.ServiceIds;

namespace ExhibitionService.DomainLib.ValueObjects.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="MascotImage"></param>
/// <param name="FrameImage"></param>
/// <param name="FontKey"></param>
public record ExhibitionDraftTheme(
    ImageId? MascotImage,
    ImageId? FrameImage,
    string FontKey
    );

using ExhibitionService.DomainLib.ValueObjects.ServiceIds;

namespace ExhibitionService.DomainLib.ValueObjects.Exhibitions;

/// <summary>
/// Defines the visual theme for an exhibition.
/// </summary>
/// <param name="MascotImage">
/// The image identifier for the exhibition mascot.
/// </param>
/// <param name="FrameImage">
/// The image identifier for the exhibition frame.
/// </param>
/// <param name="FontKey">
/// The key identifying the font used for the exhibition.
/// </param>
public record ExhibitionTheme(
    ImageId MascotImage,
    ImageId FrameImage,
    string FontKey
    );

namespace GameService.FacadeLib.Queries.DTOs.Sessions;

/// <summary>
/// Carries play choice data between application layers.
/// </summary>
/// <param name="Index">
/// The index used by the operation.
/// </param>
/// <param name="Text">
/// The display text in Danish.
/// </param>
/// <param name="TextEn">
/// The display text in English.
/// </param>
public record PlayChoiceDto(
    int Index,
    string Text,
    string? TextEn
    );

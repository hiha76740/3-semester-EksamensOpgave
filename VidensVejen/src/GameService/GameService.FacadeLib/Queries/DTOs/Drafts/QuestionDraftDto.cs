namespace GameService.FacadeLib.Queries.DTOs.Drafts;

/// <summary>
/// Carries question draft data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for question draft.
/// </param>
/// <param name="Text">
/// The display text in Danish.
/// </param>
/// <param name="TextEn">
/// The display text in English.
/// </param>
/// <param name="Choices">
/// The choices supplied for this operation.
/// </param>
public record QuestionDraftDto(
    Guid Id,
    string? Text,
    string? TextEn,
    List<ChoiceDraftDto> Choices
    );

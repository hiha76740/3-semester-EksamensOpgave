namespace GameService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// Carries the data needed for the update question draft operation.
/// </summary>
/// <param name="Text">
/// The display text in Danish.
/// </param>
/// <param name="TextEn">
/// The display text in English.
/// </param>
/// <param name="Choices">
/// The choices supplied for this operation.
/// </param>
public record UpdateQuestionDraftCommand(
    string? Text,
    string? TextEn,
    List<UpdateChoiceDraftCommand>? Choices
    );

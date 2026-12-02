namespace GameService.DomainLib.ValueObjects.Drafts;

/// <summary>
/// Carries the values used to create a question draft.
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
public record NewQuestionDraft(string? Text, string? TextEn, List<ChoiceDraft>? Choices);

namespace GameService.FacadeLib.Queries.DTOs.Drafts;

/// <summary>
/// Carries choice draft data between application layers.
/// </summary>
/// <param name="Text">
/// The display text in Danish.
/// </param>
/// <param name="TextEn">
/// The display text in English.
/// </param>
/// <param name="CorrectAnswer">
/// Whether the choice is marked as correct.
/// </param>
/// <param name="Feedback">
/// The feedback for the choice in Danish.
/// </param>
/// <param name="FeedbackEn">
/// The feedback for the choice in English.
/// </param>
public record ChoiceDraftDto(
    string? Text,
    string? TextEn,
    bool CorrectAnswer,
    string? Feedback,
    string? FeedbackEn);

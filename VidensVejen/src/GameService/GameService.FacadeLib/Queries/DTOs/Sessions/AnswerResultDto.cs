namespace GameService.FacadeLib.Queries.DTOs.Sessions;

/// <summary>
/// Carries answer result data between application layers.
/// </summary>
/// <param name="IsCorrect">
/// Whether correct.
/// </param>
/// <param name="Feedback">
/// The feedback for the choice in Danish.
/// </param>
/// <param name="FeedbackEn">
/// The feedback for the choice in English.
/// </param>
/// <param name="CorrectAnswer">
/// Whether the choice is marked as correct.
/// </param>
/// <param name="CorrectAnswerEn">
/// The correct answer en used by the operation.
/// </param>
public record AnswerResultDto(
    bool IsCorrect,
    string? Feedback,
    string? FeedbackEn,
    string CorrectAnswer,
    string? CorrectAnswerEn
    );

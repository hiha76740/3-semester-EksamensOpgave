using VidensVejen.SharedKernelLib.Exceptions;

namespace GameService.DomainLib.ValueObjects.Quizzes;

/// <summary>
/// Represents a published answer choice with its correctness flag and feedback.
/// </summary>
public record Choice
{
    /// <summary>
    /// The text in Danish.
    /// </summary>
    public string Text { get; init; }

    /// <summary>
    /// The text in English.
    /// </summary>
    public string TextEn { get; init; }
    /// <summary>
    /// Whether the selected choice is correct.
    /// </summary>
    public bool IsCorrect { get; init; }

    /// <summary>
    /// The feedback displayed for the answer choice in Danish.
    /// </summary>
    public string? Feedback { get; init; }

    /// <summary>
    /// The feedback displayed for the answer choice in English.
    /// </summary>
    public string? FeedbackEn { get; init; }

    /// <summary>
    /// Initializes a choice from the supplied values.
    /// </summary>
    /// <param name="text">
    /// The display text in Danish.
    /// </param>
    /// <param name="textEn">
    /// The display text in English.
    /// </param>
    /// <param name="isCorrect">
    /// Whether correct.
    /// </param>
    /// <param name="feedback">
    /// The feedback for the choice in Danish.
    /// </param>
    /// <param name="feedbackEn">
    /// The feedback for the choice in English.
    /// </param>
    /// <exception cref="DomainException">
    /// The choice text is missing.
    /// </exception>
    public Choice(string text, string textEn, bool isCorrect, string? feedback, string? feedbackEn)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("Choice text could not be set, no value");

        Text = text;
        TextEn = textEn;
        IsCorrect = isCorrect;
        Feedback = feedback;
        FeedbackEn = feedbackEn;
    }
}

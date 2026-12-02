using GameService.DomainLib.ValueObjects.Quizzes;
using VidensVejen.SharedKernelLib.Exceptions;

namespace GameService.DomainLib.Entities.Quizzes;

/// <summary>
/// Represents a published question with its answer choices.
/// </summary>
public class Question
{
    /// <summary>
    /// The unique identifier of this question.
    /// </summary>
    public QuestionId Id { get; init; } = null!;
    /// <summary>
    /// The text in Danish.
    /// </summary>
    public string Text { get; private set; } = string.Empty;
    /// <summary>
    /// The text in English.
    /// </summary>
    public string? TextEn { get; private set; }

    /// <summary>
    /// The choices associated with this question.
    /// </summary>
    public IReadOnlyList<Choice> Choices => _choices.AsReadOnly();

    private readonly List<Choice> _choices = [];


    /// <summary>
    /// Initializes a question from the supplied values.
    /// </summary>
    internal Question(string? text, string? textEn, List<Choice>? choices)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("Question text could not be set, no value");

        if (choices == null || choices.Count < 2)
            throw new DomainException("A question must have at least two choices");

        if (choices.Count(c => c.IsCorrect) != 1)
            throw new DomainException("A question must have exactly one correct choice");

        Id = new QuestionId(Guid.NewGuid());
        Text = text;
        TextEn = textEn;
        _choices.AddRange(choices);
    }

    // EF Core constructor
    private Question() { }
}

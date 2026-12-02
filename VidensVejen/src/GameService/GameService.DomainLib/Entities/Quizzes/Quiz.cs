using GameService.DomainLib.ValueObjects;
using GameService.DomainLib.ValueObjects.Quizzes;
using VidensVejen.SharedKernelLib.Exceptions;

namespace GameService.DomainLib.Entities.Quizzes;

/// <summary>
/// Represents a published quiz with ordered questions and presentation settings.
/// </summary>
public class Quiz
{
    /// <summary>
    /// The unique identifier of this quiz.
    /// </summary>
    public QuizId Id { get; init; } = null!;
    /// <summary>
    /// The identifier of the associated exhibition.
    /// </summary>
    public ExhibitionId ExhibitionId { get; init; } = null!;
    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// The title in English.
    /// </summary>
    public string? TitleEn { get; private set; }
    /// <summary>
    /// The layout used to display the answer choices.
    /// </summary>
    public string QuizLayout { get; private set; } = string.Empty;
    /// <summary>
    /// The message shown when the quiz finishes in Danish.
    /// </summary>
    public string? EndMessage { get; private set; }

    /// <summary>
    /// The message shown when the quiz finishes in English.
    /// </summary>
    public string? EndMessageEn { get; private set; }

    /// <summary>
    /// The instructions shown before starting the quiz in Danish.
    /// </summary>
    public string Instruction { get; private set; } = string.Empty;

    /// <summary>
    /// The instructions shown before starting the quiz in English.
    /// </summary>
    public string InstructionEn { get; private set; } = string.Empty;

    /// <summary>
    /// The questions associated with this quiz.
    /// </summary>
    public IReadOnlyList<Question> Questions => _questions.AsReadOnly();

    private readonly List<Question> _questions = [];

    /// <summary>
    /// The concurrency version used to detect changes since the record was loaded.
    /// </summary>
    public byte[] RowVersion { get; private set; } = [];


    /// <summary>
    /// Creates a quiz from the supplied values.
    /// </summary>
    /// <param name="title">
    /// The title in Danish.
    /// </param>
    /// <param name="titleEn">
    /// The title in English.
    /// </param>
    /// <param name="exhibitionId">
    /// The identifier of the associated exhibition.
    /// </param>
    /// <param name="quizLayout">
    /// The layout used to display the quiz choices.
    /// </param>
    /// <param name="endMessage">
    /// The message shown after the quiz in Danish.
    /// </param>
    /// <param name="endMessageEn">
    /// The message shown after the quiz in English.
    /// </param>
    /// <param name="questions">
    /// The questions supplied for this operation.
    /// </param>
    /// <param name="instruction">
    /// The instructions shown before the quiz in Danish.
    /// </param>
    /// <param name="instructionEn">
    /// The instructions shown before the quiz in English.
    /// </param>
    /// <returns>
    /// The resulting quiz.
    /// </returns>
    /// <exception cref="DomainException">
    /// Required quiz information is missing or the supplied questions or choices are invalid.
    /// </exception>
    public static Quiz Create(string? title, string? titleEn, Guid? exhibitionId, string? quizLayout, string? endMessage, string? endMessageEn, List<NewQuestion>? questions, string instruction, string instructionEn)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title could not be set, no value");

        if (exhibitionId == null || exhibitionId == Guid.Empty)
            throw new DomainException("ExhibitionId could not be set, no value");

        if (string.IsNullOrWhiteSpace(quizLayout))
            throw new DomainException("Quiz layout could not be set, no value");

        if (string.IsNullOrWhiteSpace(instruction))
            throw new DomainException("Instruction could not be set, no value");

        if (string.IsNullOrWhiteSpace(instructionEn))
            throw new DomainException("InstructionEn could not be set, no value");

        if (questions == null || questions.Count == 0)
            throw new DomainException("A quiz must have at least one question");

        var exhibitionKey = new ExhibitionId(exhibitionId.Value);

        var quiz = new Quiz(title, titleEn, exhibitionKey, quizLayout, endMessage, endMessageEn, questions, instruction, instructionEn);

        return quiz;
    }

    private void AddQuestion(NewQuestion newQuestion)
    {
        var question = new Question(newQuestion.Text, newQuestion.TextEn, newQuestion.Choices);
        _questions.Add(question);
    }

    private Quiz(string title, string? titleEn, ExhibitionId exhibitionId, string quizLayout, string? endMessage, string? endMessageEn, List<NewQuestion> questions, string instruction, string instructionEn)
    {
        Id = new QuizId(Guid.NewGuid());
        Title = title;
        TitleEn = titleEn;
        ExhibitionId = exhibitionId;
        QuizLayout = quizLayout;
        EndMessage = endMessage;
        EndMessageEn = endMessageEn;
        Instruction = instruction;
        InstructionEn = instructionEn;

        foreach (var question in questions)
        {
            AddQuestion(question);
        }
    }

    // EF Core constructor
    private Quiz() { }
}

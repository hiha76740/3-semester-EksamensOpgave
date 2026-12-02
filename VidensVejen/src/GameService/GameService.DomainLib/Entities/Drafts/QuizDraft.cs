using GameService.DomainLib.ValueObjects;
using GameService.DomainLib.ValueObjects.Drafts;

namespace GameService.DomainLib.Entities.Drafts;

/// <summary>
/// Represents editable quiz content before publication.
/// </summary>
public class QuizDraft
{
    /// <summary>
    /// The unique identifier of this quiz draft.
    /// </summary>
    public QuizDraftId Id { get; init; } = new QuizDraftId(Guid.NewGuid());
    /// <summary>
    /// The identifier of the associated exhibition.
    /// </summary>
    public ExhibitionId? ExhibitionId { get; private set; }
    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string? Title { get; private set; }
    /// <summary>
    /// The title in English.
    /// </summary>
    public string? TitleEn { get; private set; }
    /// <summary>
    /// The layout used to display the answer choices.
    /// </summary>
    public string? QuizLayout { get; private set; }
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
    public string? Instruction { get; private set; }

    /// <summary>
    /// The instructions shown before starting the quiz in English.
    /// </summary>
    public string? InstructionEn { get; private set; }

    /// <summary>
    /// The questions associated with this quiz draft.
    /// </summary>
    public IReadOnlyList<QuestionDraft> Questions => _questions.AsReadOnly();

    private readonly List<QuestionDraft> _questions = [];

    /// <summary>
    /// The concurrency version used to detect changes since the record was loaded.
    /// </summary>
    public byte[] RowVersion { get; private set; } = [];


    /// <summary>
    /// Creates a quiz draft from the supplied values.
    /// </summary>
    /// <returns>
    /// The resulting quiz draft.
    /// </returns>
    public static QuizDraft Create()
    {
        var draft = new QuizDraft();
        return draft;
    }

    /// <summary>
    /// Updates the .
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
    public void Update(
        string? title,
        string? titleEn,
        Guid? exhibitionId,
        string? quizLayout,
        string? endMessage,
        string? endMessageEn,
        List<NewQuestionDraft>? questions,
        string? instruction,
        string? instructionEn
        )
    {
        ExhibitionId = null;

        if (exhibitionId != null && exhibitionId != Guid.Empty)
            ExhibitionId = new ExhibitionId(exhibitionId.Value);

        Title = title;
        TitleEn = titleEn;
        QuizLayout = quizLayout;
        EndMessage = endMessage;
        EndMessageEn = endMessageEn;
        Instruction = instruction;
        InstructionEn = instructionEn;

        _questions.Clear();

        foreach (var question in questions ?? [])
        {
            AddQuestion(question);
        }
    }

    private void AddQuestion(NewQuestionDraft newQuestion)
    {
        var question = new QuestionDraft(newQuestion.Text, newQuestion.TextEn, newQuestion.Choices);
        _questions.Add(question);
    }

    // EF Core constructor
    private QuizDraft() { }
}

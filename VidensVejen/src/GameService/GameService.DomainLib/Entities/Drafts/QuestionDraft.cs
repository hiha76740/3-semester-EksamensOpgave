using GameService.DomainLib.ValueObjects.Drafts;

namespace GameService.DomainLib.Entities.Drafts;

/// <summary>
/// Represents editable question content in a draft.
/// </summary>
public class QuestionDraft
{
    /// <summary>
    /// The unique identifier of this question draft.
    /// </summary>
    public QuestionDraftId Id { get; init; } = null!;
    /// <summary>
    /// The text in Danish.
    /// </summary>
    public string? Text { get; private set; }
    /// <summary>
    /// The text in English.
    /// </summary>
    public string? TextEn { get; private set; }

    /// <summary>
    /// The choices associated with this question draft.
    /// </summary>
    public IReadOnlyList<ChoiceDraft> Choices => _choices.AsReadOnly();

    private readonly List<ChoiceDraft> _choices = [];


    /// <summary>
    /// Initializes a question draft from the supplied values.
    /// </summary>
    internal QuestionDraft(string? text, string? textEn, List<ChoiceDraft>? choices)
    {
        Id = new QuestionDraftId(Guid.NewGuid());
        Text = text;
        TextEn = textEn;

        if (choices != null)
            _choices.AddRange(choices);
    }

    // EF Core constructor
    private QuestionDraft() { }
}

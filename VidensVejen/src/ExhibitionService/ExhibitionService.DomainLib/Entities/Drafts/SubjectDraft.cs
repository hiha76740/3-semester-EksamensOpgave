using ExhibitionService.DomainLib.ValueObjects.Drafts;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;

namespace ExhibitionService.DomainLib.Entities.Drafts;

/// <summary>
/// Represents editable subject content in a draft.
/// </summary>
public class SubjectDraft
{
    /// <summary>
    /// The unique identifier of this subject draft.
    /// </summary>
    public SubjectDraftId Id { get; init; } = null!;

    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string? Title { get; private set; }

    /// <summary>
    /// The title in English.
    /// </summary>
    public string? TitleEn { get; private set; }

    /// <summary>
    /// The URL segment used to identify the subject.
    /// </summary>
    public string? Slug { get; set; }

    /// <summary>
    /// The short description in Danish.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// The short description in English.
    /// </summary>
    public string? DescriptionEn { get; private set; }


    /// <summary>
    /// Gets the published quiz identifier.
    /// </summary>
    public QuizId? QuizId { get; private set; }

    /// <summary>
    /// Gets the quiz draft identifier.
    /// </summary>
    public QuizDraftId? QuizDraftId { get; private set; }

    /// <summary>
    /// Gets whether the subject is a quiz.
    /// </summary>
    public bool IsQuiz { get; private set; }

    /// <summary>
    /// Gets the position of the subject in its exhibition draft.
    /// </summary>
    public int Position { get; private set; }

    /// <summary>
    /// The visual settings for this subject draft.
    /// </summary>
    public SubjectDraftTheme Theme { get; init; } = null!;

    private readonly List<TopicDraft> _topicDrafts = [];
    /// <summary>
    /// The topic drafts associated with this subject draft.
    /// </summary>
    public IReadOnlyList<TopicDraft> TopicDrafts => _topicDrafts.AsReadOnly();


    /// <summary>
    /// Initializes a subject draft from the supplied values.
    /// </summary>
    internal SubjectDraft(
        string? title,
        string? titleEn,
        string? slug,
        string? description,
        string? descriptionEn,
        QuizId? quizId,
        QuizDraftId? quizDraftId,
        bool isQuiz,
        int position,
        SubjectDraftTheme theme,
        List<NewTopicDraft>? topicDrafts)
    {

        Id = new SubjectDraftId(Guid.NewGuid());
        Title = title;
        TitleEn = titleEn;
        Slug = slug;
        Description = description;
        DescriptionEn = descriptionEn;
        QuizId = quizId;
        QuizDraftId = quizDraftId;
        IsQuiz = isQuiz;
        Position = position;
        Theme = theme;

        foreach (var topicDraft in topicDrafts ?? [])
        {
            var topic = new TopicDraft(
                topicDraft.Title,
                topicDraft.TitleEn,
                topicDraft.Description,
                topicDraft.DescriptionEn,
                topicDraft.Body,
                topicDraft.BodyEn,
                topicDraft.CalloutLabel,
                topicDraft.CalloutLabelEn,
                topicDraft.CalloutText,
                topicDraft.CalloutTextEn,
                topicDraft.Quote,
                topicDraft.QuoteEn,
                _topicDrafts.Count,
                topicDraft.Theme
                );

            _topicDrafts.Add(topic);
        }
    }


    // EF constructor
    private SubjectDraft() { }
}

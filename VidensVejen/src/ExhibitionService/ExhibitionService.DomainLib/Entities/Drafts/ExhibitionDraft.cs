using ExhibitionService.DomainLib.ValueObjects.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;

namespace ExhibitionService.DomainLib.Entities.Drafts;

/// <summary>
/// Represents editable exhibition content, including subject drafts and visual settings.
/// </summary>
public class ExhibitionDraft
{
    /// <summary>
    /// The unique identifier of this exhibition draft.
    /// </summary>
    public ExhibitionDraftId Id { get; init; } = new ExhibitionDraftId(Guid.NewGuid());

    /// <summary>
    /// The display name in Danish.
    /// </summary>
    public string? Name { get; private set; }

    /// <summary>
    /// The display name in English.
    /// </summary>
    public string? NameEn { get; private set; } = string.Empty;

    /// <summary>
    /// The identifier of the image used for the exhibition theme.
    /// </summary>
    public ImageId? ThemeImageId { get; private set; }

    /// <summary>
    /// The subject drafts associated with this exhibition draft.
    /// </summary>
    public IReadOnlyList<SubjectDraft> SubjectDrafts => _subjectDrafts.AsReadOnly();

    /// <summary>
    /// Gets the published exhibition being edited, when present.
    /// </summary>
    public ExhibitionId? SourceExhibitionId { get; private set; }

    /// <summary>
    /// Gets the version of the published exhibition used as the base.
    /// </summary>
    public byte[]? SourceRowVersion { get; private set; }

    /// <summary>
    /// Creates a draft linked to the published exhibition it will update.
    /// </summary>
    public static ExhibitionDraft CreateRevision(ExhibitionId sourceId, byte[] sourceRowVersion)
    {
        return new ExhibitionDraft { SourceExhibitionId = sourceId, SourceRowVersion = sourceRowVersion.ToArray() };
    }

    private readonly List<SubjectDraft> _subjectDrafts = [];

    /// <summary>
    /// The concurrency version used to detect changes since the record was loaded.
    /// </summary>
    public byte[] RowVersion { get; private set; } = [];

    /// <summary>
    /// Gets the timestamp updated when aggregate content changes.
    /// </summary>
    public DateTime LastModifiedAtUtc { get; private set; }

    /// <summary>
    /// The visual settings for this exhibition draft.
    /// </summary>
    public ExhibitionDraftTheme Theme { get; set; } = new(null, null, "system");


    /// <summary>
    /// Creates a exhibition draft from the supplied values.
    /// </summary>
    /// <returns>
    /// The resulting exhibition draft.
    /// </returns>
    public static ExhibitionDraft Create()
    {
        var exhibitionDraft = new ExhibitionDraft();
        return exhibitionDraft;
    }


    /// <summary>
    /// Updates the exhibition draft.
    /// </summary>
    /// <param name="exhibitionName">
    /// The exhibition name used by the operation.
    /// </param>
    /// <param name="exhibitionNameEn">
    /// The exhibition name en used by the operation.
    /// </param>
    /// <param name="theme">
    /// The visual settings to store with the item.
    /// </param>
    /// <param name="subjectDrafts">
    /// The subject drafts supplied for this operation.
    /// </param>
    public void UpdateExhibitionDraft(
        string? exhibitionName,
        string? exhibitionNameEn,
        ExhibitionDraftTheme theme,
        List<NewSubjectDraft>? subjectDrafts)
    {
        LastModifiedAtUtc = DateTime.UtcNow;
        Name = exhibitionName;
        NameEn = exhibitionNameEn;
        Theme = theme;

        _subjectDrafts.Clear();

        foreach (var subjectDraft in subjectDrafts ?? [])
        {
            QuizId? quizId = null;
            QuizDraftId? quizDraftId = null;

            if (subjectDraft.QuizId.HasValue)
                quizId = new QuizId(subjectDraft.QuizId.Value);

            if (subjectDraft.QuizDraftId.HasValue)
                quizDraftId = new QuizDraftId(subjectDraft.QuizDraftId.Value);

            var subject = new SubjectDraft(
                subjectDraft.Title,
                subjectDraft.TitleEn,
                subjectDraft.Slug,
                subjectDraft.Description,
                subjectDraft.DescriptionEn,
                quizId,
                quizDraftId,
                subjectDraft.IsQuiz,
                _subjectDrafts.Count,
                subjectDraft.Theme,
                subjectDraft.Topics
                );

            _subjectDrafts.Add(subject);
        }
    }

    // EF constructor
    private ExhibitionDraft() { }
}

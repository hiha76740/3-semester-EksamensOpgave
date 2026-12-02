using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.DomainLib.Entities.Exhibitions;

/// <summary>
/// Represents a published exhibition subject with topics or a linked quiz.
/// </summary>
public class Subject
{
    /// <summary>
    /// The unique identifier of this subject.
    /// </summary>
    public SubjectId Id { get; init; } = null!;

    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// The identifier of the associated published quiz.
    /// </summary>
    public QuizId? QuizId { get; private set; }

    /// <summary>
    /// The title in English.
    /// </summary>
    public string TitleEn { get; private set; } = string.Empty;


    /// <summary>
    /// The URL segment used to identify the subject.
    /// </summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// The short description in Danish.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// The short description in English.
    /// </summary>
    public string DescriptionEn { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the position of the subject in its exhibition.
    /// </summary>
    public int Position { get; private set; }


    private readonly List<Topic> _topics = [];
    /// <summary>
    /// The topics associated with this subject.
    /// </summary>
    public IReadOnlyList<Topic> Topics => _topics.AsReadOnly();

    /// <summary>
    /// The visual settings for this subject.
    /// </summary>
    public SubjectTheme Theme { get; init; } = null!;


    /// <summary>
    /// Initializes a subject from the supplied values.
    /// </summary>
    internal Subject(
        string title,
        string titleEn,
        string slug,
        string description,
        string descriptionEn,
        QuizId? quizId,
        int position,
        SubjectTheme theme,
        List<NewTopic> topics
        )
    {
        if (quizId != null)
            QuizId = quizId;

        if (quizId == null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Subject must have a title.");

            if (string.IsNullOrWhiteSpace(titleEn))
                throw new DomainException("Subject must have a english title.");

            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException("Subject must have a description.");

            if (string.IsNullOrWhiteSpace(descriptionEn))
                throw new DomainException("Subject must have a english description.");

            if (string.IsNullOrWhiteSpace(slug))
                throw new DomainException("Could not set slug, no value.");

            if (topics.Count == 0)
                throw new DomainException("A subject must have at least one topic");

            Title = title;
            TitleEn = titleEn;
            Description = description;
            DescriptionEn = descriptionEn;
            Slug = slug;

            foreach (var topic in topics)
            {
                AddTopic(topic);
            }
        }

        Id = new SubjectId(Guid.NewGuid());
        Position = position;
        Theme = theme ?? throw new DomainException("Subject must have a theme");
    }


    private void AddTopic(NewTopic newTopic)
    {
        var topic = new Topic(
            newTopic.Title,
            newTopic.TitleEn,
            newTopic.Description,
            newTopic.DescriptionEn,
            newTopic.Body,
            newTopic.BodyEn,
            newTopic.CalloutLabel,
            newTopic.CalloutLabelEn,
            newTopic.CalloutText,
            newTopic.CalloutTextEn,
            newTopic.Qoute,
            newTopic.QouteEn,
            _topics.Count,
            newTopic.Theme
            );

        _topics.Add(topic);
    }




    // EF constructor
    private Subject() { }

}

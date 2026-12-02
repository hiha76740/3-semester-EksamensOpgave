using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.DomainLib.ValueObjects.Exhibitions;

/// <summary>
/// Represents the bilingual content of a published exhibition topic.
/// </summary>
public record Topic
{
    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// The title in English.
    /// </summary>
    public string TitleEn { get; init; } = string.Empty;

    /// <summary>
    /// The short description in Danish.
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// The short description in English.
    /// </summary>
    public string DescriptionEn { get; init; } = string.Empty;

    /// <summary>
    /// The main text in Danish.
    /// </summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>
    /// The main text in English.
    /// </summary>
    public string BodyEn { get; init; } = string.Empty;

    /// <summary>
    /// The heading of the highlighted callout in Danish.
    /// </summary>
    public string CalloutLabel { get; init; } = string.Empty;

    /// <summary>
    /// The heading of the highlighted callout in English.
    /// </summary>
    public string CalloutLabelEn { get; init; } = string.Empty;

    /// <summary>
    /// The text of the highlighted callout in Danish.
    /// </summary>
    public string CalloutText { get; init; } = string.Empty;

    /// <summary>
    /// The text of the highlighted callout in English.
    /// </summary>
    public string CalloutTextEn { get; init; } = string.Empty;

    /// <summary>
    /// The mascot quote in Danish.
    /// </summary>
    public string? Quote { get; init; } = string.Empty;

    /// <summary>
    /// The mascot quote in English.
    /// </summary>
    public string? QuoteEn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the position of the topic in its subject.
    /// </summary>
    public int Position { get; private set; }


    /// <summary>
    /// The visual settings for this topic.
    /// </summary>
    public TopicTheme Theme { get; private set; } = null!;


    /// <summary>
    /// Initializes a topic from the supplied values.
    /// </summary>
    internal Topic(
        string title,
        string titleEn,
        string description,
        string descriptionEn,
        string body,
        string bodyEn,
        string calloutLabel,
        string calloutLabelEn,
        string calloutText,
        string calloutTextEn,
        string? quote,
        string? quoteEn,
        int position,
        TopicTheme theme
        )
    {

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Topic must have a title.");

        if (string.IsNullOrWhiteSpace(titleEn))
            throw new DomainException("Topic must have a english title.");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Topic must have a description.");

        if (string.IsNullOrWhiteSpace(descriptionEn))
            throw new DomainException("Topic must have a english description.");

        if (string.IsNullOrWhiteSpace(body))
            throw new DomainException("Topic must have a body.");

        if (string.IsNullOrWhiteSpace(bodyEn))
            throw new DomainException("Topic must have a english body.");

        if (string.IsNullOrWhiteSpace(calloutLabel))
            throw new DomainException("Topic must have a calloutLabel.");

        if (string.IsNullOrWhiteSpace(calloutLabelEn))
            throw new DomainException("Topic must have a english calloutLabel.");

        if (string.IsNullOrWhiteSpace(calloutText))
            throw new DomainException("Topic must have a calloutText.");

        if (string.IsNullOrWhiteSpace(calloutTextEn))
            throw new DomainException("Topic must have a english calloutText.");

        Title = title;
        TitleEn = titleEn;
        Description = description;
        DescriptionEn = descriptionEn;
        Body = body;
        BodyEn = bodyEn;
        CalloutLabel = calloutLabel;
        CalloutLabelEn = calloutLabelEn;
        CalloutText = calloutText;
        CalloutTextEn = calloutTextEn;
        Quote = quote;
        QuoteEn = quoteEn;
        Position = position;
        Theme = theme ?? throw new DomainException("Topic must have a theme");
    }

    // EF constructor
    private Topic() { }
}


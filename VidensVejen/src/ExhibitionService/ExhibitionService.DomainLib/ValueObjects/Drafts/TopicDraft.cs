namespace ExhibitionService.DomainLib.ValueObjects.Drafts;

/// <summary>
/// Represents editable topic content in a draft.
/// </summary>
public record TopicDraft
{
    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// The title in English.
    /// </summary>
    public string? TitleEn { get; init; } = string.Empty;

    /// <summary>
    /// The short description in Danish.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The short description in English.
    /// </summary>
    public string? DescriptionEn { get; init; } = string.Empty;

    /// <summary>
    /// The main text in Danish.
    /// </summary>
    public string? Body { get; init; }

    /// <summary>
    /// The main text in English.
    /// </summary>
    public string? BodyEn { get; init; } = string.Empty;

    /// <summary>
    /// The heading of the highlighted callout in Danish.
    /// </summary>
    public string? CalloutLabel { get; init; }

    /// <summary>
    /// The heading of the highlighted callout in English.
    /// </summary>
    public string? CalloutLabelEn { get; init; } = string.Empty;

    /// <summary>
    /// The text of the highlighted callout in Danish.
    /// </summary>
    public string? CalloutText { get; init; }

    /// <summary>
    /// The text of the highlighted callout in English.
    /// </summary>
    public string? CalloutTextEn { get; init; } = string.Empty;

    /// <summary>
    /// The mascot quote in Danish.
    /// </summary>
    public string? Quote { get; init; }

    /// <summary>
    /// The mascot quote in English.
    /// </summary>
    public string? QuoteEn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the position of the topic in its subject draft.
    /// </summary>
    public int Position { get; private set; }

    /// <summary>
    /// The visual settings for this topic draft.
    /// </summary>
    public TopicDraftTheme Theme { get; init; } = null!;

    /// <summary>
    /// Initializes a topic draft from the supplied values.
    /// </summary>
    internal TopicDraft(
        string? title,
        string? titleEn,
        string? description,
        string? descriptionEn,
        string? body,
        string? bodyEn,
        string? calloutLabel,
        string? calloutLabelEn,
        string? calloutText,
        string? calloutTextEn,
        string? quote,
        string? quoteEn,
        int position,
        TopicDraftTheme theme
        )
    {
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
        Theme = theme;
    }

    // EF constructor
    private TopicDraft() { }
}

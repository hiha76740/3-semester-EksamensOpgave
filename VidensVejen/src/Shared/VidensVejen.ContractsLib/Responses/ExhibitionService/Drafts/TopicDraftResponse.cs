namespace VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;

/// <summary>
/// Returns the bilingual content of an exhibition topic draft.
/// </summary>
/// <param name="Title">
/// The title in Danish. This can be null.
/// </param>
/// <param name="TitleEn">
/// The title in English. This can be null.
/// </param>
/// <param name="Description">
/// The short description in Danish. This can be null.
/// </param>
/// <param name="DescriptionEn">
/// The short description in English. This can be null.
/// </param>
/// <param name="Body">
/// The main text in Danish. This can be null.
/// </param>
/// <param name="BodyEn">
/// The main text in English. This can be null.
/// </param>
/// <param name="CalloutLabel">
/// The heading of the highlighted callout in Danish. This can be null.
/// </param>
/// <param name="CalloutLabelEn">
/// The heading of the highlighted callout in English. This can be null.
/// </param>
/// <param name="CalloutText">
/// The text in the highlighted callout in Danish. This can be null.
/// </param>
/// <param name="CalloutTextEn">
/// The text in the highlighted callout in English. This can be null.
/// </param>
/// <param name="Quote">
/// The mascot quote in Danish. This can be null.
/// </param>
/// <param name="QuoteEn">
/// The mascot quote in English. This can be null.
/// </param>
/// <param name="ButtonColor">
/// The button background color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="TextColor">
/// The text color in hexadecimal #RRGGBB format.
/// </param>
/// <example>
/// {
///     "title": "Forebyggelse",
///     "titleEn": "Prevention",
///     "description": "Lær, hvordan vi kan reducere affald.",
///     "descriptionEn": "Learn how we can reduce waste.",
///     "body": "Brug en drikkedunk, som du kan fylde igen.",
///     "bodyEn": "Use a water bottle you can refill.",
///     "calloutLabel": "Prøv selv",
///     "calloutLabelEn": "Try it yourself",
///     "calloutText": "Tag en drikkedunk med på tur.",
///     "calloutTextEn": "Bring a reusable water bottle on your trip.",
///     "quote": "Det bedste affald er det, vi aldrig skaber.",
///     "quoteEn": "The best waste is the waste we never create.",
///     "buttonColor": "#176354",
///     "textColor": "#FFFFFF"
/// }
/// </example>
public record TopicDraftResponse(
    string? Title,
    string? TitleEn,
    string? Description,
    string? DescriptionEn,
    string? Body,
    string? BodyEn,
    string? CalloutLabel,
    string? CalloutLabelEn,
    string? CalloutText,
    string? CalloutTextEn,
    string? Quote,
    string? QuoteEn,
    string ButtonColor,
    string TextColor
    )
{
    /// <summary>
    /// The title in Danish. This can be null.
    /// </summary>
    public string? Title { get; init; } = Title;

    /// <summary>
    /// The title in English. This can be null.
    /// </summary>
    public string? TitleEn { get; init; } = TitleEn;

    /// <summary>
    /// The short description in Danish. This can be null.
    /// </summary>
    public string? Description { get; init; } = Description;

    /// <summary>
    /// The short description in English. This can be null.
    /// </summary>
    public string? DescriptionEn { get; init; } = DescriptionEn;

    /// <summary>
    /// The main text in Danish. This can be null.
    /// </summary>
    public string? Body { get; init; } = Body;

    /// <summary>
    /// The main text in English. This can be null.
    /// </summary>
    public string? BodyEn { get; init; } = BodyEn;

    /// <summary>
    /// The heading of the highlighted callout in Danish. This can be null.
    /// </summary>
    public string? CalloutLabel { get; init; } = CalloutLabel;

    /// <summary>
    /// The heading of the highlighted callout in English. This can be null.
    /// </summary>
    public string? CalloutLabelEn { get; init; } = CalloutLabelEn;

    /// <summary>
    /// The text in the highlighted callout in Danish. This can be null.
    /// </summary>
    public string? CalloutText { get; init; } = CalloutText;

    /// <summary>
    /// The text in the highlighted callout in English. This can be null.
    /// </summary>
    public string? CalloutTextEn { get; init; } = CalloutTextEn;
    /// <summary>
    /// The mascot quote in Danish. This can be null.
    /// </summary>
    public string? Quote { get; init; } = Quote;

    /// <summary>
    /// The mascot quote in English. This can be null.
    /// </summary>
    public string? QuoteEn { get; init; } = QuoteEn;

    /// <summary>
    /// The color of the button.
    /// </summary>
    public string ButtonColor { get; init; } = ButtonColor;

    /// <summary>
    /// The color of the button.
    /// </summary>
    public string TextColor { get; init; } = TextColor;

}

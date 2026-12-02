namespace VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;

/// <summary>
/// Describes a subject with topic content or a published quiz for exhibition publication.
/// </summary>
/// <param name="Title">
/// The title in Danish.
/// </param>
/// <param name="TitleEn">
/// The title in English.
/// </param>
/// <param name="Slug">
/// The URL segment used to open the subject.
/// </param>
/// <param name="Description">
/// The short description in Danish.
/// </param>
/// <param name="DescriptionEn">
/// The short description in English.
/// </param>
/// <param name="ButtonColor">
/// The button background color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="TextColor">
/// The text color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="QuizId">
/// The identifier of the published quiz. This is null when the subject has no published quiz assigned.
/// </param>
/// <param name="Topics">
/// The topics in display order.
/// </param>
/// <param name="Layout">
/// The layout used to display the subject topics.
/// </param>
/// <example>
/// {
///     "title": "Affaldshierarkiet",
///     "titleEn": "The waste hierarchy",
///     "slug": "affaldshierarkiet",
///     "description": "Lær, hvordan vi kan reducere affald.",
///     "descriptionEn": "Learn how we can reduce waste.",
///     "buttonColor": "#176354",
///     "textColor": "#FFFFFF",
///     "quizId": null,
///     "topics": [
///         {
///             "title": "Forebyggelse",
///             "titleEn": "Prevention",
///             "description": "Lær, hvordan vi kan reducere affald.",
///             "descriptionEn": "Learn how we can reduce waste.",
///             "body": "Brug en drikkedunk, som du kan fylde igen.",
///             "bodyEn": "Use a water bottle you can refill.",
///             "calloutLabel": "Prøv selv",
///             "calloutLabelEn": "Try it yourself",
///             "calloutText": "Tag en drikkedunk med på tur.",
///             "calloutTextEn": "Bring a reusable water bottle on your trip.",
///             "qoute": "Det bedste affald er det, vi aldrig skaber.",
///             "qouteEn": "The best waste is the waste we never create.",
///             "buttonColor": "#176354",
///             "textColor": "#FFFFFF"
///         }
///     ],
///     "layout": "buttons"
/// }
/// </example>
public record PublishSubjectRequest(
    string Title,
    string TitleEn,
    string Slug,
    string Description,
    string DescriptionEn,
    string ButtonColor,
    string TextColor,
    Guid? QuizId,
    List<PublishTopicRequest> Topics,
    string Layout = "buttons"
    )
{
    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string Title { get; init; } = Title;

    /// <summary>
    /// The title in English.
    /// </summary>
    public string TitleEn { get; init; } = TitleEn;

    /// <summary>
    /// The URL segment used to open the subject.
    /// </summary>
    public string Slug { get; init; } = Slug;

    /// <summary>
    /// The short description in Danish.
    /// </summary>
    public string Description { get; init; } = Description;

    /// <summary>
    /// The short description in English.
    /// </summary>
    public string DescriptionEn { get; init; } = DescriptionEn;

    /// <summary>
    /// The identifier of the published quiz. This is null when the subject has no published quiz assigned.
    /// </summary>
    public Guid? QuizId { get; init; } = QuizId;

    /// <summary>
    /// The color of the button.
    /// </summary>
    public string ButtonColor { get; init; } = ButtonColor;

    /// <summary>
    /// The color of the text in hex format.
    /// </summary>
    public string TextColor { get; init; } = TextColor;

    /// <summary>
    /// The topics in display order in hex format.
    /// </summary>
    public List<PublishTopicRequest> Topics { get; init; } = Topics;

    /// <summary>
    /// The layout used to display the subject topics.
    /// </summary>
    public string Layout { get; set; } = Layout;

}

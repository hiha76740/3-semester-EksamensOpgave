namespace VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;

/// <summary>
/// Returns a published subject with its topic content or linked quiz.
/// </summary>
/// <param name="Id">
/// The identifier of the published subject.
/// </param>
/// <param name="Slug">
/// The URL segment used to open the subject.
/// </param>
/// <param name="Title">
/// The title in Danish.
/// </param>
/// <param name="TitleEn">
/// The title in English.
/// </param>
/// <param name="Description">
/// The short description in Danish.
/// </param>
/// <param name="DescriptionEn">
/// The short description in English.
/// </param>
/// <param name="QuizId">
/// The identifier of the published quiz. This is null when the subject has no published quiz assigned.
/// </param>
/// <param name="ButtonColor">
/// The button background color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="TextColor">
/// The text color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="Topics">
/// The topics in display order.
/// </param>
/// <param name="Layout">
/// The layout used to display the subject topics.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174009",
///     "slug": "affaldshierarkiet",
///     "title": "Affaldshierarkiet",
///     "titleEn": "The waste hierarchy",
///     "description": "Lær, hvordan vi kan reducere affald.",
///     "descriptionEn": "Learn how we can reduce waste.",
///     "quizId": null,
///     "buttonColor": "#176354",
///     "textColor": "#FFFFFF",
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
///             "quote": "Det bedste affald er det, vi aldrig skaber.",
///             "quoteEn": "The best waste is the waste we never create.",
///             "buttonColor": "#176354",
///             "textColor": "#FFFFFF"
///         }
///     ],
///     "layout": "buttons"
/// }
/// </example>
public record SubjectResponse(
    Guid Id,
    string Slug,
    string Title,
    string TitleEn,
    string Description,
    string DescriptionEn,
    Guid? QuizId,
    string ButtonColor,
    string TextColor,
    IReadOnlyList<TopicResponse> Topics,
    string Layout = "buttons"
    )
{

    /// <summary>
    /// The identifier of the published subject.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The URL segment used to open the subject.
    /// </summary>
    public string Slug { get; init; } = Slug;

    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string Title { get; init; } = Title;

    /// <summary>
    /// The short description in Danish.
    /// </summary>
    public string Description { get; init; } = Description;

    /// <summary>
    /// The identifier of the published quiz. This is null when the subject has no published quiz assigned.
    /// </summary>
    public Guid? QuizId { get; init; } = QuizId;

    /// <summary>
    /// The button background color in hexadecimal #RRGGBB format.
    /// </summary>
    public string ButtonColor { get; init; } = ButtonColor;

    /// <summary>
    /// The text color in hexadecimal #RRGGBB format.
    /// </summary>
    public string TextColor { get; init; } = TextColor;

    /// <summary>
    /// The topics in display order.
    /// </summary>
    public IReadOnlyList<TopicResponse> Topics { get; init; } = Topics;

    /// <summary>
    /// The layout used to display the subject topics.
    /// </summary>
    public string Layout { get; set; } = Layout;
}

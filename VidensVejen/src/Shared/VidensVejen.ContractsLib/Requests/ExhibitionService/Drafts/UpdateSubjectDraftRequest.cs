namespace VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;

/// <summary>
/// Describes a subject in an exhibition draft, including its content or quiz references.
/// </summary>
/// <param name="Id">
/// The subject draft identifier supplied by the client. Saving the exhibition draft recreates its subject drafts.
/// </param>
/// <param name="Title">
/// The title in Danish. This can be null.
/// </param>
/// <param name="TitleEn">
/// The title in English. This can be null.
/// </param>
/// <param name="Slug">
/// The URL segment used to open the subject. This can be null.
/// </param>
/// <param name="Description">
/// The short description in Danish. This can be null.
/// </param>
/// <param name="DescriptionEn">
/// The short description in English. This can be null.
/// </param>
/// <param name="QuizId">
/// The identifier of the published quiz. This is null when the subject has no published quiz assigned.
/// </param>
/// <param name="QuizDraftId">
/// The identifier of the quiz draft. This is null when the subject has no quiz draft assigned.
/// </param>
/// <param name="IsQuiz">
/// Whether the subject is configured as a quiz.
/// </param>
/// <param name="ButtonColor">
/// The button background color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="TextColor">
/// The text color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="TopicDrafts">
/// The topic drafts in display order.
/// </param>
/// <param name="Layout">
/// The layout used to display the subject topics.
/// </param>
/// <example>
/// {
///     "id": "00000000-0000-0000-0000-000000000000",
///     "title": "Affaldshierarkiet",
///     "titleEn": "The waste hierarchy",
///     "slug": "affaldshierarkiet",
///     "description": "Lær, hvordan vi kan reducere affald.",
///     "descriptionEn": "Learn how we can reduce waste.",
///     "quizId": null,
///     "quizDraftId": null,
///     "isQuiz": false,
///     "buttonColor": "#176354",
///     "textColor": "#FFFFFF",
///     "topicDrafts": [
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
public record UpdateSubjectDraftRequest(
    Guid Id,
    string? Title,
    string? TitleEn,
    string? Slug,
    string? Description,
    string? DescriptionEn,
    Guid? QuizId,
    Guid? QuizDraftId,
    bool IsQuiz,
    string ButtonColor,
    string TextColor,
    List<UpdateTopicDraftRequest> TopicDrafts,
    string Layout = "buttons"
    )

{
    /// <summary>
    /// The identifier of the published quiz. This is null when the subject has no published quiz assigned.
    /// </summary>
    public Guid? QuizId { get; init; } = QuizId;

    /// <summary>
    /// The identifier of the quiz draft. This is null when the subject has no quiz draft assigned.
    /// </summary>
    public Guid? QuizDraftId { get; init; } = QuizDraftId;

    /// <summary>
    /// Whether the subject is configured as a quiz.
    /// </summary>
    public bool IsQuiz { get; init; } = IsQuiz;

    /// <summary>
    /// The subject draft identifier supplied by the client. Saving the exhibition draft recreates its subject drafts.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The title in Danish. This can be null.
    /// </summary>
    public string? Title { get; init; } = Title;

    /// <summary>
    /// The title in English. This can be null.
    /// </summary>
    public string? TitleEn { get; init; } = TitleEn;

    /// <summary>
    /// The URL segment used to open the subject. This can be null.
    /// </summary>
    public string? Slug { get; init; } = Slug;

    /// <summary>
    /// The short description in Danish. This can be null.
    /// </summary>
    public string? Description { get; init; } = Description;

    /// <summary>
    /// The short description in English. This can be null.
    /// </summary>
    public string? DescriptionEn { get; init; } = DescriptionEn;

    /// <summary>
    /// The button background color in hexadecimal #RRGGBB format.
    /// </summary>
    public string ButtonColor { get; init; } = ButtonColor;

    /// <summary>
    /// The text color in hexadecimal #RRGGBB format.
    /// </summary>
    public string TextColor { get; init; } = TextColor;

    /// <summary>
    /// The topic drafts in display order.
    /// </summary>
    public List<UpdateTopicDraftRequest> TopicDrafts { get; init; } = TopicDrafts;

    /// <summary>
    /// The layout of the subject
    /// </summary>
    public string Layout { get; set; } = Layout;
}

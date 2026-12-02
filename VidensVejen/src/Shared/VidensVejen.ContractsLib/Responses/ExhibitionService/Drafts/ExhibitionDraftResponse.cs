namespace VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;

/// <summary>
/// Returns an exhibition draft with its theme image, subject drafts and version.
/// </summary>
/// <param name="Id">
/// The identifier of the exhibition draft.
/// </param>
/// <param name="Name">
/// The name of the exhibition draft in Danish. This can be null.
/// </param>
/// <param name="NameEn">
/// The name of the exhibition draft in English. This can be null.
/// </param>
/// <param name="MascotImageId">
/// The ImageService identifier of the exhibition mascot image.
/// </param>
/// <param name="FrameImageId">
/// The ImageService identifier of the exhibition frame image.
/// </param>
/// <param name="FontKey">
/// The font of the text
/// </param>
/// <param name="SourceExhibitionId">
/// The identifier of the published exhibition being revised. This is null for a new exhibition draft.
/// </param>
/// <param name="RowVersion">
/// The current version of the exhibition draft, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <param name="SubjectDrafts">
/// The subject drafts in display order.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174007",
///     "name": "Affald og genbrug",
///     "nameEn": "Waste and recycling",
///     "mascotImageId": "123e4567-e89b-42d3-a456-426614174014",
///     "frameImageId": "123e4567-e89b-42d3-a456-426614174004",
///     "fontKey": "system",
///     "sourceExhibitionId": "123e4567-e89b-42d3-a456-426614174001",
///     "rowVersion": "AAAAAAAAB9E=",
///     "subjectDrafts": [
///         {
///             "id": "123e4567-e89b-42d3-a456-426614174008",
///             "title": "Affaldshierarkiet",
///             "titleEn": "The waste hierarchy",
///             "slug": "affaldshierarkiet",
///             "description": "Lær, hvordan vi kan reducere affald.",
///             "descriptionEn": "Learn how we can reduce waste.",
///             "quizId": null,
///             "quizDraftId": null,
///             "isQuiz": false,
///             "buttonColor": "#176354",
///             "textColor": "#FFFFFF",
///             "topicDrafts": [
///                 {
///                     "title": "Forebyggelse",
///                     "titleEn": "Prevention",
///                     "description": "Lær, hvordan vi kan reducere affald.",
///                     "descriptionEn": "Learn how we can reduce waste.",
///                     "body": "Brug en drikkedunk, som du kan fylde igen.",
///                     "bodyEn": "Use a water bottle you can refill.",
///                     "calloutLabel": "Prøv selv",
///                     "calloutLabelEn": "Try it yourself",
///                     "calloutText": "Tag en drikkedunk med på tur.",
///                     "calloutTextEn": "Bring a reusable water bottle on your trip.",
///                     "quote": "Det bedste affald er det, vi aldrig skaber.",
///                     "quoteEn": "The best waste is the waste we never create.",
///                     "buttonColor": "#176354",
///                     "textColor": "#FFFFFF"
///                 }
///             ],
///             "layout": "buttons"
///         }
///     ]
/// }
/// </example>
public record ExhibitionDraftResponse(
    Guid Id,
    string? Name,
    string? NameEn,
    Guid? MascotImageId,
    Guid? FrameImageId,
    string FontKey,
    Guid? SourceExhibitionId,
    byte[] RowVersion,
    IReadOnlyList<SubjectDraftResponse> SubjectDrafts
    )
{
    /// <summary>
    /// The identifier of the exhibition draft.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The name of the exhibition draft in Danish. This can be null.
    /// </summary>
    public string? Name { get; init; } = Name;

    /// <summary>
    /// The name of the exhibition draft in English. This can be null.
    /// </summary>
    public string? NameEn { get; init; } = NameEn;

    /// <summary>
    /// The ImageService identifier of the exhibition mascot image.
    /// </summary>
    public Guid? MascotImageId { get; init; } = MascotImageId;

    /// <summary>
    /// The ImageService identifier of the exhibition frame image.
    /// </summary>
    public Guid? FrameImageId { get; init; } = FrameImageId;

    /// <summary>
    /// The font of the text.
    /// </summary>
    public string FontKey { get; init; } = FontKey;

    /// <summary>
    /// The identifier of the published exhibition being revised. This is null for a new exhibition draft.
    /// </summary>
    public Guid? SourceExhibitionId { get; init; } = SourceExhibitionId;

    /// <summary>
    /// The current version of the exhibition draft, returned as Base64 in JSON for subsequent operations that check concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;

    /// <summary>
    /// The subject drafts in display order.
    /// </summary>
    public IReadOnlyList<SubjectDraftResponse> SubjectDrafts { get; init; } = SubjectDrafts;
}


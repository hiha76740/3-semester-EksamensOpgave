namespace VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;

/// <summary>
/// Supplies exhibition draft content for a save or for creating a revision of a published exhibition.
/// </summary>
/// <param name="Name">
/// The name of the exhibition draft in Danish. This can be null.
/// </param>
/// <param name="NameEn">
/// The name of the exhibition draft in English. This can be null.
/// </param>
/// <param name="MascotImageId">
/// The ImageService identifier of the exhibition mascot image. This can be null.
/// </param>
/// <param name="FrameImageId">
/// The ImageService identifier of the exhibition frame image. This can be null.
/// </param>
/// <param name="FontKey">
/// The font of the text.
/// </param>
/// <param name="SubjectDrafts">
/// The subject drafts in display order.
/// </param>
/// <param name="RowVersion">
/// The current draft version when saving, or the current published exhibition version when creating a revision. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "name": "Affald og genbrug",
///     "nameEn": "Waste and recycling",
///     "mascotImageId": "123e4567-e89b-42d3-a456-426614174014",
///     "frameImageId": "123e4567-e89b-42d3-a456-426614174004",
///     "fontKey": "system",
///     "subjectDrafts": [
///         {
///             "id": "00000000-0000-0000-0000-000000000000",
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
///     ],
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record UpdateExhibitionDraftRequest(
    string? Name,
    string? NameEn,
    Guid? MascotImageId,
    Guid? FrameImageId,
    string FontKey,
    List<UpdateSubjectDraftRequest> SubjectDrafts,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The name of the exhibition draft in Danish. This can be null.
    /// </summary>
    public string? Name { get; init; } = Name;

    /// <summary>
    /// The name of the exhibition draft in English. This can be null.
    /// </summary>
    public string? NameEn { get; init; } = NameEn;

    /// <summary>
    /// The ImageService identifier of the exhibition mascot image. This can be null.
    /// </summary>
    public Guid? MascotImageId { get; init; } = MascotImageId;

    /// <summary>
    /// The ImageService identifier of the exhibition frame image. This can be null.
    /// </summary>
    public Guid? FrameImageId { get; init; } = FrameImageId;

    /// <summary>
    /// The font of the text.
    /// </summary>
    public string FontKey { get; init; } = FontKey;

    /// <summary>
    /// The subject drafts in display order.
    /// </summary>
    public List<UpdateSubjectDraftRequest> SubjectDrafts { get; init; } = SubjectDrafts;

    /// <summary>
    /// The current draft version when saving, or the current published exhibition version when creating a revision. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

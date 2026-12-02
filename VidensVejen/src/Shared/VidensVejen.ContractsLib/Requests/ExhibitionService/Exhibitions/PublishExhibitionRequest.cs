namespace VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;

/// <summary>
/// Supplies the exhibition content and draft version for publication.
/// </summary>
/// <param name="Id">
/// The identifier assigned to a newly published exhibition. For a revision, the route identifies the draft and the existing exhibition keeps its identifier.
/// </param>
/// <param name="ExhibitionName">
/// The exhibition name in Danish.
/// </param>
/// <param name="ExhibitionNameEn">
/// The exhibition name in English.
/// </param>
/// <param name="MascotImageId">
/// The ImageService identifier of the exhibition mascot image.
/// </param>
/// <param name="FrameImageId">
/// The ImageService identifier of the exhibition frame image.
/// </param>
/// <param name="FontKey">
/// The text font.
/// </param>
/// <param name="Subjects">
/// The subjects in display order.
/// </param>
/// <param name="RowVersion">
/// The version of the exhibition draft used when publishing a revision. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174007",
///     "exhibitionName": "Affald og genbrug",
///     "exhibitionNameEn": "Waste and recycling",
///     "mascotImageId": "123e4567-e89b-42d3-a456-426614174014",
///     "frameImageId": "123e4567-e89b-42d3-a456-426614174004",
///     "fontKey": "system",
///     "subjects": [
///         {
///             "title": "Affaldshierarkiet",
///             "titleEn": "The waste hierarchy",
///             "slug": "affaldshierarkiet",
///             "description": "Lær, hvordan vi kan reducere affald.",
///             "descriptionEn": "Learn how we can reduce waste.",
///             "buttonColor": "#176354",
///             "textColor": "#FFFFFF",
///             "quizId": null,
///             "topics": [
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
///                     "qoute": "Det bedste affald er det, vi aldrig skaber.",
///                     "qouteEn": "The best waste is the waste we never create.",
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
public record PublishExhibitionRequest(
    Guid Id,
    string ExhibitionName,
    string ExhibitionNameEn,
    Guid MascotImageId,
    Guid FrameImageId,
    string FontKey,
    List<PublishSubjectRequest> Subjects,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The identifier assigned to a newly published exhibition. For a revision, the route identifies the draft and the existing exhibition keeps its identifier.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The exhibition name in Danish.
    /// </summary>
    public string ExhibitionName { get; init; } = ExhibitionName;

    /// <summary>
    /// The exhibition name in English.
    /// </summary>
    public string ExhibitionNameEn { get; init; } = ExhibitionNameEn;

    /// <summary>
    /// The ImageService identifier of the exhibition mascot image.
    /// </summary>
    public Guid MascotImageId { get; init; } = MascotImageId;

    /// <summary>
    /// The ImageService identifier of the exhibition frame image.
    /// </summary>
    public Guid FrameImageId { get; init; } = FrameImageId;

    /// <summary>
    /// The text font.
    /// </summary>
    public string FontKey { get; init; } = FontKey;

    /// <summary>
    /// The subjects in display order.
    /// </summary>
    public List<PublishSubjectRequest> Subjects { get; init; } = Subjects;

    /// <summary>
    /// The version of the exhibition draft used when publishing a revision. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

namespace VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;

/// <summary>
/// Returns a published exhibition with its theme image, subjects and version.
/// </summary>
/// <param name="Id">
/// The identifier of the published exhibition.
/// </param>
/// <param name="Title">
/// The title in Danish.
/// </param>
/// <param name="TitleEn">
/// The title in English.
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
/// <param name="Subjects">
/// The subjects in display order.
/// </param>
/// <param name="RowVersion">
/// The current version of the published exhibition, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174001",
///     "title": "Affald og genbrug",
///     "titleEn": "Waste and recycling",
///     "mascotImageId": "123e4567-e89b-42d3-a456-426614174014",
///     "frameImageId": "123e4567-e89b-42d3-a456-426614174004",
///     "fontKey": "system",
///     "subjects": [
///         {
///             "id": "123e4567-e89b-42d3-a456-426614174009",
///             "slug": "affaldshierarkiet",
///             "title": "Affaldshierarkiet",
///             "titleEn": "The waste hierarchy",
///             "description": "Lær, hvordan vi kan reducere affald.",
///             "descriptionEn": "Learn how we can reduce waste.",
///             "quizId": null,
///             "buttonColor": "#176354",
///             "textColor": "#FFFFFF",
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
public record ExhibitionResponse(
    Guid Id,
    string Title,
    string TitleEn,
    Guid MascotImageId,
    Guid FrameImageId,
    string FontKey,
    IReadOnlyList<SubjectResponse> Subjects,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The identifier of the published exhibition.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The title in Danish.
    /// </summary>
    public string Title { get; init; } = Title;

    /// <summary>
    /// The title in English.
    /// </summary>
    public string TitleEn { get; init; } = TitleEn;

    /// <summary>
    /// The ImageService identifier of the exhibition mascot image.
    /// </summary>
    public Guid MascotImageId { get; init; } = MascotImageId;

    /// <summary>
    /// The ImageService identifier of the exhibition frame image.
    /// </summary>
    public Guid FrameImageId { get; init; } = FrameImageId;

    /// <summary>
    /// The font of the text.
    /// </summary>
    public string FontKey { get; init; } = FontKey;

    /// <summary>
    /// The subjects in display order.
    /// </summary>
    public IReadOnlyList<SubjectResponse> Subjects { get; init; } = Subjects;

    /// <summary>
    /// The current version of the published exhibition, returned as Base64 in JSON for subsequent operations that check concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

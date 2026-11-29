namespace VidensVejen.ContractsLib.Responses.ExhibitionService.Drafts;

/// <summary>
/// Identifies the revision draft created from a published exhibition.
/// </summary>
/// <param name="Id">
/// The identifier of the exhibition revision draft.
/// </param>
/// <param name="RowVersion">
/// The current version of the exhibition revision draft, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174007",
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record CreatedExhibitionRevisionResponse(
    Guid Id,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The identifier of the exhibition revision draft.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The current version of the exhibition revision draft, returned as Base64 in JSON for subsequent operations that check concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

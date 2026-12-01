namespace VidensVejen.ContractsLib.Responses.ExhibitionService.Exhibitions;

/// <summary>
/// Identifies a published exhibition and supplies its display name and version.
/// </summary>
/// <param name="Id">
/// The identifier of the published exhibition.
/// </param>
/// <param name="Name">
/// The Danish display name of the published exhibition.
/// </param>
/// <param name="RowVersion">
/// The current version of the published exhibition, returned as Base64 in JSON for subsequent operations that check concurrency.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174001",
///     "name": "Affald og genbrug",
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record ExhibitionNameResponse(
    Guid Id,
    string Name,
    byte[] RowVersion
    )
{
    /// <summary>
    /// The identifier of the published exhibition.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The Danish display name of the published exhibition.
    /// </summary>
    public string Name { get; init; } = Name;

    /// <summary>
    /// The current version of the published exhibition, returned as Base64 in JSON for subsequent operations that check concurrency.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}

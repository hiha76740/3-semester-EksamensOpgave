namespace ExhibitionService.DomainLib.ValueObjects.Exhibitions;

/// <summary>
/// Represents the strongly typed identifier of an exhibition.
/// </summary>
/// <param name="Value">
/// The underlying value of the exhibition id.
/// </param>
public record ExhibitionId(Guid Value);

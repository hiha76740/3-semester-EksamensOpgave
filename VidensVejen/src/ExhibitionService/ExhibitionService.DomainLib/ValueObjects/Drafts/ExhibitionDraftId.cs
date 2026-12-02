namespace ExhibitionService.DomainLib.ValueObjects.Drafts;

/// <summary>
/// Represents the strongly typed identifier of an exhibition draft.
/// </summary>
/// <param name="Value">
/// The underlying value of the exhibition draft id.
/// </param>
public record ExhibitionDraftId(Guid Value);

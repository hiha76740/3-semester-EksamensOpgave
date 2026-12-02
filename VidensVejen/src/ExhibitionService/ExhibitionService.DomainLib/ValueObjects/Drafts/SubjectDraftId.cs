namespace ExhibitionService.DomainLib.ValueObjects.Drafts;

/// <summary>
/// Represents the strongly typed identifier of a subject draft.
/// </summary>
/// <param name="Value">
/// The underlying value of the subject draft id.
/// </param>
public record SubjectDraftId(Guid Value);

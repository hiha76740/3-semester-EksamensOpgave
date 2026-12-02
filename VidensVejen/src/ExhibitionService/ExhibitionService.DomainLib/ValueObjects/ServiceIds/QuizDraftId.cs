namespace ExhibitionService.DomainLib.ValueObjects.ServiceIds;

/// <summary>
/// Represents the strongly typed identifier of a quiz draft.
/// </summary>
/// <param name="Value">
/// The underlying value of the quiz draft id.
/// </param>
public record QuizDraftId(Guid Value);

namespace GameService.DomainLib.Entities.Drafts;

/// <summary>
/// Represents the strongly typed identifier of a question draft.
/// </summary>
/// <param name="Value">
/// The underlying value of the question draft id.
/// </param>
public record QuestionDraftId(Guid Value);

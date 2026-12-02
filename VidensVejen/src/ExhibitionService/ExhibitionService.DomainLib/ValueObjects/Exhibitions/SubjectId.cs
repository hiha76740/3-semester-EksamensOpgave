namespace ExhibitionService.DomainLib.ValueObjects.Exhibitions;

/// <summary>
/// Represents the strongly typed identifier of a subject.
/// </summary>
/// <param name="Value">
/// The underlying value of the subject id.
/// </param>
public record SubjectId(Guid Value);

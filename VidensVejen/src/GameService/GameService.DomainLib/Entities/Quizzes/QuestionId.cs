namespace GameService.DomainLib.Entities.Quizzes;

/// <summary>
/// Represents the strongly typed identifier of a question.
/// </summary>
/// <param name="Value">
/// The underlying value of the question id.
/// </param>
public record QuestionId(Guid Value);

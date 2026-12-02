namespace GameService.DomainLib.Entities.Quizzes;

/// <summary>
/// Represents the strongly typed identifier of a quiz.
/// </summary>
/// <param name="Value">
/// The underlying value of the quiz id.
/// </param>
public record QuizId(Guid Value);

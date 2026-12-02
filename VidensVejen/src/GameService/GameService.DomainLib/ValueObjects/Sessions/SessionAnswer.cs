namespace GameService.DomainLib.ValueObjects.Sessions;

/// <summary>
/// Records the choice selected for a question during a quiz session.
/// </summary>
/// <param name="QuestionId">
/// The identifier of the associated question.
/// </param>
/// <param name="ChoiceIndex">
/// The choice index used by the operation.
/// </param>
/// <param name="IsCorrect">
/// Whether correct.
/// </param>
public record SessionAnswer(Guid QuestionId, int ChoiceIndex, bool IsCorrect);

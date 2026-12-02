namespace GameService.FacadeLib.Commands.DTOs.Sessions;

/// <summary>
/// Carries the data needed for the answer question operation.
/// </summary>
/// <param name="SessionId">
/// The identifier of the associated session.
/// </param>
/// <param name="QuestionId">
/// The identifier of the associated question.
/// </param>
/// <param name="ChoiceIndex">
/// The choice index used by the operation.
/// </param>
public record AnswerQuestionCommand(
    Guid SessionId,
    Guid QuestionId,
    int ChoiceIndex
    );

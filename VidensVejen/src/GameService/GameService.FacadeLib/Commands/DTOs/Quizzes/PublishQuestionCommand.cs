namespace GameService.FacadeLib.Commands.DTOs.Quizzes;

/// <summary>
/// Carries the data needed for the publish question operation.
/// </summary>
/// <param name="Text">
/// The display text in Danish.
/// </param>
/// <param name="TextEn">
/// The display text in English.
/// </param>
/// <param name="Choices">
/// The choices supplied for this operation.
/// </param>
public record PublishQuestionCommand(
    string Text,
    string TextEn,
    List<PublishChoiceCommand> Choices
    );

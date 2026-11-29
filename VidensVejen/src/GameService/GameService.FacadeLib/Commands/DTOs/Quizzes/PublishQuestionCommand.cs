namespace GameService.FacadeLib.Commands.DTOs.Quizzes;

/// <summary>
/// 
/// </summary>
/// <param name="Text"></param>
/// <param name="TextEn"></param>
/// <param name="Choices"></param>
public record PublishQuestionCommand(
    string Text,
    string TextEn,
    List<PublishChoiceCommand> Choices
    );

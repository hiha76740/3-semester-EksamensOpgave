namespace GameService.DomainLib.ValueObjects.Quizzes;

/// <summary>
/// Carries the values used to create a question.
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
public record NewQuestion(string Text, string TextEn, List<Choice> Choices);

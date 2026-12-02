namespace GameService.FacadeLib.Queries.DTOs.Sessions;

/// <summary>
/// Carries play quiz data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for play quiz.
/// </param>
/// <param name="Title">
/// The title in Danish.
/// </param>
/// <param name="TitleEn">
/// The title in English.
/// </param>
/// <param name="QuizLayout">
/// The layout used to display the quiz choices.
/// </param>
/// <param name="EndMessage">
/// The message shown after the quiz in Danish.
/// </param>
/// <param name="EndMessageEn">
/// The message shown after the quiz in English.
/// </param>
/// <param name="Questions">
/// The questions supplied for this operation.
/// </param>
public record PlayQuizDto(
    Guid Id,
    string? Title,
    string? TitleEn,
    string? QuizLayout,
    string? EndMessage,
    string? EndMessageEn,
    List<PlayQuestionDto> Questions
    );

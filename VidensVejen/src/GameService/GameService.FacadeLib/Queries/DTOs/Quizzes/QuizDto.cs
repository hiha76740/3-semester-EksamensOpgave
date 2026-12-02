namespace GameService.FacadeLib.Queries.DTOs.Quizzes;

/// <summary>
/// Carries quiz data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for quiz.
/// </param>
/// <param name="Title">
/// The title in Danish.
/// </param>
/// <param name="TitleEn">
/// The title in English.
/// </param>
/// <param name="ExhibitionId">
/// The identifier of the associated exhibition.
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
/// <param name="Instruction">
/// The instructions shown before the quiz in Danish.
/// </param>
/// <param name="InstructionEn">
/// The instructions shown before the quiz in English.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record QuizDto(
    Guid Id,
    string Title,
    string? TitleEn,
    Guid ExhibitionId,
    string QuizLayout,
    string? EndMessage,
    string? EndMessageEn,
    List<QuestionDto> Questions,
    string Instruction,
    string InstructionEn,
    byte[] RowVersion
    );

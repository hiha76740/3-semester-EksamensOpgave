namespace GameService.FacadeLib.Commands.DTOs.Quizzes;

/// <summary>
/// Carries the data needed for the publish quiz operation.
/// </summary>
/// <param name="DraftId">
/// The identifier of the associated draft.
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
/// <param name="Questions">
/// The questions supplied for this operation.
/// </param>
/// <param name="EndMessage">
/// The message shown after the quiz in Danish.
/// </param>
/// <param name="EndMessageEn">
/// The message shown after the quiz in English.
/// </param>
/// <param name="Instruction">
/// The instructions shown before the quiz in Danish.
/// </param>
/// <param name="InstructionEn">
/// The instructions shown before the quiz in English.
/// </param>
/// <param name="DraftRowVersion">
/// The draft row version supplied for this operation.
/// </param>
public record PublishQuizCommand(
    Guid DraftId,
    string Title,
    string TitleEn,
    Guid ExhibitionId,
    string QuizLayout,
    List<PublishQuestionCommand> Questions,
    string? EndMessage,
    string? EndMessageEn,
    string Instruction,
    string InstructionEn,
    byte[] DraftRowVersion
    );

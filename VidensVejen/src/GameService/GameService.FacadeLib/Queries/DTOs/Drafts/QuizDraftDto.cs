namespace GameService.FacadeLib.Queries.DTOs.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="Title"></param>
/// <param name="TitleEn"></param>
/// <param name="ExhibitionId"></param>
/// <param name="QuizLayout"></param>
/// <param name="EndMessage"></param>
/// <param name="EndMessageEn"></param>
/// <param name="Questions"></param>
/// <param name="Instruction"></param>
/// <param name="InstructionEn"></param>
/// <param name="RowVersion"></param>
public record QuizDraftDto(
    Guid Id,
    string? Title,
    string? TitleEn,
    Guid? ExhibitionId,
    string? QuizLayout,
    string? EndMessage,
    string? EndMessageEn,
    List<QuestionDraftDto> Questions,
    string? Instruction,
    string? InstructionEn,
    byte[] RowVersion
    );

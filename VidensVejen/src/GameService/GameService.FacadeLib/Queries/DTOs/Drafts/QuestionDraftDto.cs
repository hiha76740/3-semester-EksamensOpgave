namespace GameService.FacadeLib.Queries.DTOs.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="Text"></param>
/// <param name="TextEn"></param>
/// <param name="Choices"></param>
public record QuestionDraftDto(
    Guid Id,
    string? Text,
    string? TextEn,
    List<ChoiceDraftDto> Choices
    );

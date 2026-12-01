namespace ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="Title"></param>
/// <param name="TitleEn"></param>
/// <param name="Slug"></param>
/// <param name="Description"></param>
/// <param name="DescriptionEn"></param>
/// <param name="QuizId"></param>
/// <param name="QuizDraftId"></param>
/// <param name="IsQuiz"></param>
/// <param name="ButtonColor"></param>
/// <param name="TextColor"></param>
/// <param name="TopicDrafts"></param>
/// <param name="Layout">The layout used to display the subject topics.</param>
public record UpdateSubjectDraftCommand(
    Guid Id,
    string? Title,
    string? TitleEn,
    string? Slug,
    string? Description,
    string? DescriptionEn,
    Guid? QuizId,
    Guid? QuizDraftId,
    bool IsQuiz,
    string ButtonColor,
    string TextColor,
    List<UpdateTopicDraftCommand> TopicDrafts,
    string Layout = "buttons"
    );

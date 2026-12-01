namespace ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

/// <summary>
/// 
/// </summary>
/// <param name="Title"></param>
/// <param name="TitleEn"></param>
/// <param name="Slug"></param>
/// <param name="Description"></param>
/// <param name="DescriptionEn"></param>
/// <param name="QuizId"></param>
/// <param name="ButtonColor"></param>
/// <param name="TextColor"></param>
/// <param name="Topics"></param>
/// <param name="Layout">The layout used to display the subject topics.</param>
public record PublishSubjectCommand(
    string Title,
    string TitleEn,
    string Slug,
    string Description,
    string DescriptionEn,
    Guid? QuizId,
    string ButtonColor,
    string TextColor,
    List<PublishTopicCommand> Topics,
    string Layout = "buttons"
    );

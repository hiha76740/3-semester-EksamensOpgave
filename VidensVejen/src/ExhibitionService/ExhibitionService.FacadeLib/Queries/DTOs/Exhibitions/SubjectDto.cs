namespace ExhibitionService.FacadeLib.Queries.DTOs.Exhibitions;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="Slug"></param>
/// <param name="Title"></param>
/// <param name="TitleEn"></param>
/// <param name="Description"></param>
/// <param name="DescriptionEn"></param>
/// <param name="QuizId"></param>
/// <param name="ButtonColor"></param>
/// <param name="TextColor"></param>
/// <param name="Topics"></param>
/// <param name="Layout">The layout used to display the subject topics.</param>
public record SubjectDto(
    Guid Id,
    string Slug,
    string Title,
    string TitleEn,
    string Description,
    string DescriptionEn,
    Guid? QuizId,
    string ButtonColor,
    string TextColor,
    IReadOnlyList<TopicDto> Topics,
    string Layout = "buttons"
    );

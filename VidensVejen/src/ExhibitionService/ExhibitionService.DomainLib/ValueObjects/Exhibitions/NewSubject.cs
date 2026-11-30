namespace ExhibitionService.DomainLib.ValueObjects.Exhibitions;

/// <summary>
/// 
/// </summary>
/// <param name="Title"></param>
/// <param name="TitleEn"></param>
/// <param name="Slug"></param>
/// <param name="Description"></param>
/// <param name="DescriptionEn"></param>
/// <param name="QuizId"></param>
/// <param name="Topics"></param>
public record NewSubject(
    string Title,
    string TitleEn,
    string Slug,
    string Description,
    string DescriptionEn,
    Guid? QuizId,
    List<NewTopic> Topics);

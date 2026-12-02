namespace ExhibitionService.DomainLib.ValueObjects.Exhibitions;

/// <summary>
/// Carries the values used to create a subject.
/// </summary>
/// <param name="Title">
/// The title in Danish.
/// </param>
/// <param name="TitleEn">
/// The title in English.
/// </param>
/// <param name="Slug">
/// The URL segment used to identify the subject.
/// </param>
/// <param name="Description">
/// The short description in Danish.
/// </param>
/// <param name="DescriptionEn">
/// The short description in English.
/// </param>
/// <param name="QuizId">
/// The identifier of the associated quiz.
/// </param>
/// <param name="Theme">
/// The visual settings to store with the item.
/// </param>
/// <param name="Topics">
/// The topics supplied for this operation.
/// </param>
public record NewSubject(
    string Title,
    string TitleEn,
    string Slug,
    string Description,
    string DescriptionEn,
    Guid? QuizId,
    SubjectTheme Theme,
    List<NewTopic> Topics);

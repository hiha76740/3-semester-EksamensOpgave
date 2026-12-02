namespace ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

/// <summary>
/// Carries the data needed for the publish subject operation.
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
/// <param name="ButtonColor">
/// The button background color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="TextColor">
/// The text color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="Topics">
/// The topics supplied for this operation.
/// </param>
/// <param name="Layout">
/// The layout used to display the subject topics.
/// </param>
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

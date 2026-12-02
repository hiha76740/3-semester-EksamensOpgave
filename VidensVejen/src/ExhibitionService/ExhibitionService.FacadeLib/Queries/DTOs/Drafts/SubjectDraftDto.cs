namespace ExhibitionService.FacadeLib.Queries.DTOs.Drafts;

/// <summary>
/// Carries subject draft data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for subject draft.
/// </param>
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
/// <param name="QuizDraftId">
/// The identifier of the associated quiz draft.
/// </param>
/// <param name="IsQuiz">
/// Whether quiz.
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
public record SubjectDraftDto(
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
    List<TopicDraftDto> Topics,
    string Layout = "buttons"
    );

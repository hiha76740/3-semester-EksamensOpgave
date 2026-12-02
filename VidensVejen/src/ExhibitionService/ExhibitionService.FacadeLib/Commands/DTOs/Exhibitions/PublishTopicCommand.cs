namespace ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

/// <summary>
/// Carries the data needed for the publish topic operation.
/// </summary>
/// <param name="Title">
/// The title in Danish.
/// </param>
/// <param name="TitleEn">
/// The title in English.
/// </param>
/// <param name="Description">
/// The short description in Danish.
/// </param>
/// <param name="DescriptionEn">
/// The short description in English.
/// </param>
/// <param name="Body">
/// The main text in Danish.
/// </param>
/// <param name="BodyEn">
/// The main text in English.
/// </param>
/// <param name="CalloutLabel">
/// The heading of the highlighted callout in Danish.
/// </param>
/// <param name="CalloutLabelEn">
/// The heading of the highlighted callout in English.
/// </param>
/// <param name="CalloutText">
/// The text of the highlighted callout in Danish.
/// </param>
/// <param name="CalloutTextEn">
/// The text of the highlighted callout in English.
/// </param>
/// <param name="Qoute">
/// The qoute used by the operation.
/// </param>
/// <param name="QouteEn">
/// The qoute en used by the operation.
/// </param>
/// <param name="ButtonColor">
/// The button background color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="TextColor">
/// The text color in hexadecimal #RRGGBB format.
/// </param>
public record PublishTopicCommand(
    string Title,
    string TitleEn,
    string Description,
    string DescriptionEn,
    string Body,
    string BodyEn,
    string CalloutLabel,
    string CalloutLabelEn,
    string CalloutText,
    string CalloutTextEn,
    string? Qoute,
    string? QouteEn,
    string ButtonColor,
    string TextColor
    );

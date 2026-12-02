namespace ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// Carries the data needed for the update topic draft operation.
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
/// <param name="Quote">
/// The mascot quote in Danish.
/// </param>
/// <param name="QuoteEn">
/// The mascot quote in English.
/// </param>
/// <param name="ButtonColor">
/// The button background color in hexadecimal #RRGGBB format.
/// </param>
/// <param name="TextColor">
/// The text color in hexadecimal #RRGGBB format.
/// </param>
public record UpdateTopicDraftCommand(
    string? Title,
    string? TitleEn,
    string? Description,
    string? DescriptionEn,
    string? Body,
    string? BodyEn,
    string? CalloutLabel,
    string? CalloutLabelEn,
    string? CalloutText,
    string? CalloutTextEn,
    string? Quote,
    string? QuoteEn,
    string ButtonColor,
    string TextColor
    );

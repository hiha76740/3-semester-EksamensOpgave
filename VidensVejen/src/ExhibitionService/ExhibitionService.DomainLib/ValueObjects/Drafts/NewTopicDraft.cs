namespace ExhibitionService.DomainLib.ValueObjects.Drafts;

/// <summary>
/// Carries the values used to create a topic draft.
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
/// <param name="Theme">
/// The visual settings to store with the item.
/// </param>
public record NewTopicDraft(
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
    TopicDraftTheme Theme
    );

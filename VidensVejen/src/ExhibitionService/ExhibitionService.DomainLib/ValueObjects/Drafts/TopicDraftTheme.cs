using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.DomainLib.ValueObjects.Drafts;

/// <summary>
/// Represents the button and text colors for a topic.
/// </summary>
/// <remarks>The button and text colors use the seven-character hexadecimal format.</remarks>
public record TopicDraftTheme
{
    /// <summary>
    /// The hexadecimal color used for the topic button.
    /// </summary>
    public string ButtonColor { get; init; }

    /// <summary>
    /// The hexadecimal color used for the topic text.
    /// </summary>
    public string TextColor { get; init; }


    /// <summary>
    /// Initializes the theme with the selected button and text colors.
    /// </summary>
    /// <param name="buttonColor">
    /// The button background color in hexadecimal #RRGGBB format.
    /// </param>
    /// <param name="textColor">
    /// The text color in hexadecimal #RRGGBB format.
    /// </param>
    /// <exception cref="DomainException">
    /// The button or text color is missing or is outside the required hexadecimal format.
    /// </exception>
    public TopicDraftTheme(string buttonColor, string textColor)
    {
        if (string.IsNullOrWhiteSpace(buttonColor))
            throw new DomainException("Topic must have a button color");

        if (string.IsNullOrWhiteSpace(textColor))
            throw new DomainException("Topic must have a text color");

        var normalizedButtonColor = buttonColor.Trim();
        var normalizedTextColor = textColor.Trim();

        if (normalizedButtonColor.Length != 7 ||
            normalizedButtonColor.StartsWith('#') == false ||
            normalizedButtonColor.Skip(1).All(char.IsAsciiHexDigit) == false)
        {
            throw new DomainException("Topic button color could not be set, invalid hex format");
        }

        if (normalizedTextColor.Length != 7 ||
            normalizedTextColor.StartsWith('#') == false ||
            normalizedTextColor.Skip(1).All(char.IsAsciiHexDigit) == false)
        {
            throw new DomainException("Topic text color could not be set, invalid hex format");
        }

        ButtonColor = normalizedButtonColor;
        TextColor = normalizedTextColor;
    }
}

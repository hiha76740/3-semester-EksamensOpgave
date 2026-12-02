using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.DomainLib.ValueObjects.Exhibitions;

/// <summary>
/// Represents the button and text colors for a topic.
/// </summary>
/// <remarks>The button and text colors use the seven-character hexadecimal format.</remarks>
public record TopicTheme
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
    /// Initializes a topic theme with valid button and text colors.
    /// </summary>
    /// <param name="buttonColor">
    /// The hexadecimal color used for the topic button.
    /// </param>
    /// <param name="textColor">
    /// The hexadecimal color used for the topic text.
    /// </param>
    /// <exception cref="DomainException">
    /// Thrown when a color is missing or not in the expected seven-character hexadecimal format.
    /// </exception>
    public TopicTheme(string buttonColor, string textColor)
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

using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.DomainLib.ValueObjects.Drafts;

/// <summary>
/// Represents the button and text colors for a subject.
/// </summary>
/// <remarks>The button and text colors use the seven-character hexadecimal format.</remarks>
public record SubjectDraftTheme
{
    /// <summary>
    /// The hexadecimal color used for the subject button.
    /// </summary>
    public string ButtonColor { get; init; }

    /// <summary>
    /// The hexadecimal color used for the subject text.
    /// </summary>
    public string TextColor { get; init; }

    /// <summary>
    /// Gets the layout used to display this subject's topics.
    /// </summary>
    public string Layout { get; init; }


    /// <summary>
    /// Initializes the theme with the selected button and text colors.
    /// </summary>
    /// <param name="buttonColor">
    /// The button background color in hexadecimal #RRGGBB format.
    /// </param>
    /// <param name="textColor">
    /// The text color in hexadecimal #RRGGBB format.
    /// </param>
    /// <param name="layout">
    /// The layout used for the subject topics.
    /// </param>
    /// <exception cref="DomainException">
    /// The button or text color is missing or is outside the required hexadecimal format.
    /// </exception>
    public SubjectDraftTheme(string buttonColor, string textColor, string layout = "buttons")
    {
        if (string.IsNullOrWhiteSpace(buttonColor))
            throw new DomainException("Subject must have a button color");

        if (string.IsNullOrWhiteSpace(textColor))
            throw new DomainException("Subject must have a text color");

        var normalizedButtonColor = buttonColor.Trim();
        var normalizedTextColor = textColor.Trim();

        if (normalizedButtonColor.Length != 7 ||
            normalizedButtonColor.StartsWith('#') == false ||
            normalizedButtonColor.Skip(1).All(char.IsAsciiHexDigit) == false)
        {
            throw new DomainException("Subject button color could not be set, invalid hex format");
        }

        if (normalizedTextColor.Length != 7 ||
            normalizedTextColor.StartsWith('#') == false ||
            normalizedTextColor.Skip(1).All(char.IsAsciiHexDigit) == false)
        {
            throw new DomainException("Subject text color could not be set, invalid hex format");
        }

        ButtonColor = normalizedButtonColor;
        TextColor = normalizedTextColor;
        Layout = layout switch
        {
            "hierarchy" => "hierarchy",
            "cards" => "cards",
            _ => "buttons"
        };
    }
}

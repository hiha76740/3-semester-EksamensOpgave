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
    /// 
    /// </summary>
    /// <param name="buttonColor"></param>
    /// <param name="textColor"></param>
    /// <exception cref="DomainException"></exception>
    public SubjectDraftTheme(string buttonColor, string textColor)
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
    }
}

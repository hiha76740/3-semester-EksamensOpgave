namespace VidensVejen.KioskUiLib;

/// <summary>Selects the text for the active kiosk language.</summary>
public static class KioskLanguage
{
    /// <summary>Returns the English translation when available, or the Danish text.</summary>
    public static string Text(bool english, string? danish, string? translation)
    {
        if (english && !string.IsNullOrWhiteSpace(translation))
        {
            return translation;
        }

        return danish ?? string.Empty;
    }
}

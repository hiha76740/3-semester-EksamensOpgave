namespace VidensVejen.Kiosk.Web.Helpers;

internal static class KioskLanguage
{
    internal static string Text(bool english, string? danish, string? translation)
    {
        if (english && !string.IsNullOrWhiteSpace(translation))
        {
            return translation;
        }

        return danish ?? string.Empty;
    }
}

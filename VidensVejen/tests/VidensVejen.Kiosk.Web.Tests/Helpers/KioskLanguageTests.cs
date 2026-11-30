using VidensVejen.KioskUiLib;

namespace VidensVejen.Kiosk.Web.Tests.Helpers;

public class KioskLanguageTests
{
    [Theory]
    [InlineData(false, "Dansk", "English", "Dansk")]
    [InlineData(true, "Dansk", "English", "English")]
    [InlineData(true, "Dansk", null, "Dansk")]
    [InlineData(true, "Dansk", "  ", "Dansk")]
    [InlineData(false, null, "English", "")]
    [InlineData(true, null, null, "")]
    public void Text_GivenLanguageAndTranslation_ReturnsExpectedText(
        bool english, string? danish, string? translation, string expected)
    {
        // Act
        var result = KioskLanguage.Text(english, danish, translation);

        // Assert
        Assert.Equal(expected, result);
    }
}

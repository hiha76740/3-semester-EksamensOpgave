using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.DomainLib.Tests.Exhibitions;

public class TopicThemeTests
{
    [Theory]
    [InlineData("#000000", "#FFFFFF")]
    [InlineData("#aBc123", "#123AbC")]
    public void Create_GivenValidColors_PreservesValues(string buttonColor, string textColor)
    {
        // Act
        var theme = new TopicTheme(buttonColor, textColor);

        // Assert
        Assert.Equal(buttonColor, theme.ButtonColor);
        Assert.Equal(textColor, theme.TextColor);
    }

    [Fact]
    public void Create_GivenSurroundingWhitespace_TrimsBothColors()
    {
        // Act
        var theme = new TopicTheme("  #123456  ", "  #ABCDEF  ");

        // Assert
        Assert.Equal("#123456", theme.ButtonColor);
        Assert.Equal("#ABCDEF", theme.TextColor);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("123456")]
    [InlineData("#12345")]
    [InlineData("#1234567")]
    [InlineData("#GGGGGG")]
    [InlineData("red")]
    [InlineData("#12 456")]
    public void Create_GivenInvalidButtonColor_Throws(string? color)
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => new TopicTheme(color!, "#FFFFFF"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("123456")]
    [InlineData("#12345")]
    [InlineData("#1234567")]
    [InlineData("#GGGGGG")]
    [InlineData("red")]
    [InlineData("#12 456")]
    public void Create_GivenInvalidTextColor_Throws(string? color)
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => new TopicTheme("#000000", color!));
    }
}

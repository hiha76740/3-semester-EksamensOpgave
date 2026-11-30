namespace VidensVejen.Kiosk.Web.Tests.Games;

public class QuizIntroComponentTests : BunitContext
{
    [Fact]
    public void Start_GivenClick_NotifiesParent()
    {
        // Arrange
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        var calls = 0;
        var cut = Render<QuizIntroComponent>(p => p.Add(c => c.Quiz, KioskTestData.Quiz(Guid.NewGuid()))
            .Add(c => c.English, true).Add(c => c.Start, () => calls++));

        // Act
        cut.Find("button").Click();

        // Assert
        Assert.Equal(1, calls);
        Assert.Contains("Choose answer", cut.Markup);
    }

    [Fact]
    public void Render_GivenBusy_DisablesStart()
    {
        // Arrange
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();

        // Act
        var cut = Render<QuizIntroComponent>(p => p.Add(c => c.Quiz, KioskTestData.Quiz(Guid.NewGuid()))
            .Add(c => c.Busy, true));

        // Assert
        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }
}

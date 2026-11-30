namespace VidensVejen.Kiosk.Web.Tests.Games;

public class QuizResultComponentTests : BunitContext
{
    [Fact]
    public void Render_GivenResult_ShowsScoreAndInvokesNavigation()
    {
        // Arrange
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        var retry = 0;
        var home = 0;
        var cut = Render<QuizResultComponent>(p => p.Add(c => c.Result, new SessionScoreResponse(3, 4, 75))
            .Add(c => c.English, true).Add(c => c.AverageText, "Average: 50%")
            .Add(c => c.Retry, () => retry++).Add(c => c.GoHome, () => home++));

        // Act
        cut.FindAll("button")[0].Click();
        cut.FindAll("button")[1].Click();

        // Assert
        Assert.Contains("You got 3 out of 4 correct!", cut.Markup);
        Assert.Contains("75 %", cut.Markup);
        Assert.Contains("Average: 50%", cut.Markup);
        Assert.Contains("Well done!", cut.Markup);
        Assert.Equal(1, retry);
        Assert.Equal(1, home);
    }
}

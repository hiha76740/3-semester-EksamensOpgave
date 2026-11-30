namespace VidensVejen.Kiosk.Web.Tests.Exhibitions;

public class SubjectComponentTests : BunitContext
{
    [Fact]
    public void Click_GivenTopic_ShowsEnglishAndNotifiesParent()
    {
        // Arrange
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        var subject = KioskTestData.Subject();
        TopicResponse? selected = null;
        var cut = Render<SubjectComponent>(p => p.Add(c => c.Subject, subject)
            .Add(c => c.English, true).Add(c => c.OpenTopic, value => selected = value));

        // Act
        cut.Find("button").Click();

        // Assert
        Assert.Contains("About waste", cut.Markup);
        Assert.Contains("Recycling", cut.Markup);
        Assert.Same(subject.Topics[0], selected);
        Assert.Contains("#123456", cut.Find("button").GetAttribute("style"));
    }
}

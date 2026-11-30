namespace VidensVejen.Kiosk.Web.Tests.Exhibitions;

public class TopicComponentTests : BunitContext
{
    [Theory]
    [InlineData(false, "Genbrug", "Brødtekst", "Prøv selv", "Citat")]
    [InlineData(true, "Recycling", "Body", "Try it", "Quote")]
    public void Render_GivenLanguage_ShowsTopicContent(
        bool english, string title, string body, string label, string quote)
    {
        // Act
        var cut = Render<TopicComponent>(p => p.Add(c => c.Topic, KioskTestData.Topic()).Add(c => c.English, english));

        // Assert
        Assert.Contains(title, cut.Markup);
        Assert.Contains(body, cut.Markup);
        Assert.Contains(label, cut.Markup);
        Assert.Contains(quote, cut.Markup);
    }
}

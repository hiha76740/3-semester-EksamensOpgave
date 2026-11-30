namespace VidensVejen.Web.Tests.Exhibitions;

public class ExhibitionOverviewComponentTests : BunitContext
{
    public ExhibitionOverviewComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public void Render_GivenReadOnly_HidesActionsAndDrafts()
    {
        // Act
        var cut = Render<ExhibitionOverviewComponent>(p => p.Add(c => c.Published,
            [new ExhibitionNameResponse(Guid.NewGuid(), "Affald", [])]));

        // Assert
        Assert.Contains("Affald", cut.Markup);
        Assert.DoesNotContain(cut.FindAll("button"), b => b.TextContent.Contains("Slet") || b.TextContent.Contains("Ændre"));
        Assert.DoesNotContain("Kladde uden navn", cut.Markup);
    }

    [Fact]
    public void Edit_GivenDraft_NavigatesToEditor()
    {
        // Arrange
        var id = Guid.NewGuid();
        var draft = new ExhibitionDraftResponse(id, null, null, null, null, "system", null, [], []);
        var cut = Render<ExhibitionOverviewComponent>(p => p.Add(c => c.Drafts, [draft])
            .Add(c => c.ShowDrafts, true).Add(c => c.CanEdit, true));
        Assert.Contains("Kladde uden navn", cut.Markup);

        // Act
        cut.FindComponents<RadzenButton>().Single(b => b.Instance.Text == "Ændre").Find("button").Click();

        // Assert
        Assert.EndsWith($"exhibition/drafts/{id:D}", Services.GetRequiredService<NavigationManager>().Uri);
    }

    [Fact]
    public void Delete_GivenPublished_ReturnsSelectedExhibition()
    {
        // Arrange
        var exhibition = new ExhibitionNameResponse(Guid.NewGuid(), "Affald", [1]);
        ExhibitionNameResponse? deleted = null;
        var cut = Render<ExhibitionOverviewComponent>(p => p.Add(c => c.Published, [exhibition])
            .Add(c => c.CanDeletePublished, true).Add(c => c.DeletePublished, value => deleted = value));

        // Act
        cut.FindAll("button").Single(b => b.TextContent.Contains("Slet")).Click();

        // Assert
        Assert.Same(exhibition, deleted);
    }
}

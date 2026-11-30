namespace VidensVejen.Web.Tests.Games;

public class QuizOverviewComponentTests : BunitContext
{
    public QuizOverviewComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void Render_GivenPublishedPermissions_ShowsOnlyAllowedActions(bool edit, bool delete)
    {
        // Arrange
        var quiz = new QuizResponse(Guid.NewGuid(), "Quiz", "Quiz EN", Guid.NewGuid(), "Vertikalt", null, null, [], "Instructions", "Instructions EN", [1]);

        // Act
        var cut = Render<QuizOverviewComponent>(parameter => parameter.Add(c => c.Published, [quiz])
            .Add(c => c.CanEdit, edit).Add(c => c.CanDeletePublished, delete));

        // Assert
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(edit, cut.FindAll("button").Any(b => b.TextContent.Contains("Ændre som kladde")));
            Assert.Equal(delete, cut.FindAll("button").Any(b => b.TextContent.Contains("Slet")));
        });
    }

    [Fact]
    public void Delete_GivenPublishedQuiz_InvokesCallbackWithSameQuiz()
    {
        // Arrange
        var quiz = new QuizResponse(Guid.NewGuid(), "Quiz", "Quiz EN", Guid.NewGuid(), "Vertikalt", null, null, [], "Instructions", "Instructions EN", [1]);
        QuizResponse? selected = null;
        var cut = Render<QuizOverviewComponent>(parameter => parameter.Add(c => c.Published, [quiz])
            .Add(c => c.CanDeletePublished, true).Add(c => c.DeletePublished, value => selected = value));

        // Act
        cut.FindAll("button").Single(b => b.TextContent.Contains("Slet")).Click();

        // Assert
        Assert.Same(quiz, selected);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Render_GivenDraftPublishPermission_ShowsPublishAction(bool publish)
    {
        // Arrange
        var draft = new QuizDraftResponse(Guid.NewGuid(), "", null, null, null, null, null, [], null, null, [1]);

        // Act
        var cut = Render<QuizOverviewComponent>(parameter => parameter.Add(c => c.Drafts, [draft])
            .Add(c => c.ShowDrafts, true).Add(c => c.CanPublish, publish));

        // Assert
        cut.WaitForAssertion(() =>
        {
            Assert.Contains("Kladde uden titel", cut.Markup);
            Assert.Equal(publish, cut.FindAll("button").Any(b => b.TextContent.Contains("Publicér")));
        });
    }
}

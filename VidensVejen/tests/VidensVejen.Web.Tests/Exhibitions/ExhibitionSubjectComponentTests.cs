namespace VidensVejen.Web.Tests.Exhibitions;

public class ExhibitionSubjectComponentTests : BunitContext
{
    private readonly Mock<IQuizService> _quizzes = new();

    public ExhibitionSubjectComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        Services.AddSingleton(_quizzes.Object);
        _quizzes.Setup(s => s.GetPublishedAsync()).ReturnsAsync([]);
    }

    [Fact]
    public void Edit_GivenColors_UpdatesSubject()
    {
        // Arrange
        var model = new ExhibitionSubjectInputModel();
        var cut = Render<ExhibitionSubjectComponent>(p => p.Add(c => c.Model, model).Add(c => c.ExhibitionName, "Affald"));

        // Act
        cut.FindAll("input[type=color]")[0].Change("#123456");
        cut.FindAll("input[type=color]")[1].Change("#ABCDEF");

        // Assert
        Assert.Equal("#123456", model.ButtonColor);
        Assert.Equal("#ABCDEF", model.TextColor);
        _quizzes.Verify(s => s.GetPublishedAsync(), Times.Never);
    }

    [Fact]
    public void Remove_GivenTopic_RemovesOnlySelectedTopic()
    {
        // Arrange
        var first = new ExhibitionTopicInputModel { Title = "First" };
        var second = new ExhibitionTopicInputModel { Title = "Second" };
        var model = new ExhibitionSubjectInputModel();
        model.Topics.AddRange([first, second]);
        var cut = Render<ExhibitionSubjectComponent>(p => p.Add(c => c.Model, model).Add(c => c.ExhibitionName, "Affald"));

        // Act
        cut.FindAll("button").First(b => b.TextContent.Contains("Fjern")).Click();

        // Assert
        Assert.Same(second, Assert.Single(model.Topics));
    }

    [Fact]
    public async Task Select_GivenPublishedQuiz_ReplacesDraftReference()
    {
        // Arrange
        var id = Guid.NewGuid();
        var model = new ExhibitionSubjectInputModel { IsQuiz = true, QuizDraftId = Guid.NewGuid() };
        var cut = Render<ExhibitionSubjectComponent>(p => p.Add(c => c.Model, model).Add(c => c.ExhibitionName, "Affald"));

        // Act
        await cut.InvokeAsync(() => cut.FindComponent<RadzenDropDown<string>>().Instance.Change.InvokeAsync(id.ToString()));

        // Assert
        Assert.Equal(id, model.QuizId);
        Assert.Null(model.QuizDraftId);
    }

    [Fact]
    public void Load_GivenFailure_ShowsRetryAndCanRecover()
    {
        // Arrange
        _quizzes.SetupSequence(s => s.GetPublishedAsync()).ThrowsAsync(new HttpRequestException("Unavailable")).ReturnsAsync([]);
        var model = new ExhibitionSubjectInputModel { IsQuiz = true };
        var cut = Render<ExhibitionSubjectComponent>(p => p.Add(c => c.Model, model).Add(c => c.ExhibitionName, "Affald"));
        Assert.Contains("Quizzerne kunne ikke hentes.", cut.Markup);

        // Act
        cut.FindAll("button").Single(b => b.TextContent.Contains("Prøv igen")).Click();

        // Assert
        cut.WaitForAssertion(() => Assert.DoesNotContain("Quizzerne kunne ikke hentes.", cut.Markup));
        _quizzes.Verify(s => s.GetPublishedAsync(), Times.Exactly(2));
    }
}

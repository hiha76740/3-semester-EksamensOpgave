namespace VidensVejen.Web.Tests.Games;

public class QuizAnswersDialogComponentTests : BunitContext
{
    public QuizAnswersDialogComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public void Add_GivenClick_AppendsAnswer()
    {
        // Arrange
        var answers = new QuizQuestionInputModel().Answers;
        var cut = Render<QuizAnswersDialogComponent>(p => p.Add(c => c.Answers, answers));

        // Act
        cut.FindAll("button").Single(b => b.TextContent.Contains("Tilføj svar")).Click();

        // Assert
        Assert.Equal(3, answers.Count);
        Assert.All(cut.FindComponents<QuizAnswerComponent>(), c => Assert.True(c.Instance.CanRemove));
    }

    [Fact]
    public async Task MarkCorrect_GivenAnotherAnswer_LeavesOnlyOneCorrect()
    {
        // Arrange
        var answers = new QuizQuestionInputModel().Answers;
        var cut = Render<QuizAnswersDialogComponent>(p => p.Add(c => c.Answers, answers));

        // Act
        await cut.InvokeAsync(() => cut.FindComponents<QuizAnswerComponent>()[1].Instance.MarkCorrect.InvokeAsync());

        // Assert
        Assert.False(answers[0].IsCorrect);
        Assert.True(answers[1].IsCorrect);
    }

    [Fact]
    public async Task Remove_GivenCorrectAnswer_SelectsRemainingFirstAnswer()
    {
        // Arrange
        var answers = new QuizQuestionInputModel().Answers;
        answers.Add(new QuizAnswerInputModel());
        var removed = answers[0];
        var cut = Render<QuizAnswersDialogComponent>(p => p.Add(c => c.Answers, answers));

        // Act
        await cut.InvokeAsync(() => cut.FindComponents<QuizAnswerComponent>()[0].Instance.Remove.InvokeAsync());

        // Assert
        Assert.Equal(2, answers.Count);
        Assert.DoesNotContain(removed, answers);
        Assert.True(answers[0].IsCorrect);
        Assert.All(cut.FindComponents<QuizAnswerComponent>(), c => Assert.False(c.Instance.CanRemove));
    }

    [Fact]
    public void Save_GivenClick_ClosesWithAnswers()
    {
        // Arrange
        var answers = new QuizQuestionInputModel().Answers;
        _ = Services.GetRequiredService<DialogService>().OpenAsync<QuizAnswersDialogComponent>("Test");
        object? closed = null;
        Services.GetRequiredService<DialogService>().OnClose += value => closed = value;
        var cut = Render<QuizAnswersDialogComponent>(p => p.Add(c => c.Answers, answers));

        // Act
        cut.FindAll("button").Single(b => b.TextContent.Contains("Gem svarmuligheder")).Click();

        // Assert
        Assert.Same(answers, closed);
    }
}

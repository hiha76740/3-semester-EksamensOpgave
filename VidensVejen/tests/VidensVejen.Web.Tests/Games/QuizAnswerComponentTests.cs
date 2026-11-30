namespace VidensVejen.Web.Tests.Games;

public class QuizAnswerComponentTests : BunitContext
{
    public QuizAnswerComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public void Edit_GivenFeedback_UpdatesModelAndNotifiesParent()
    {
        // Arrange
        var answer = new QuizAnswerInputModel();
        var changes = 0;
        var cut = Render<QuizAnswerComponent>(parameter => parameter
            .Add(c => c.Answer, answer)
            .Add(c => c.Number, 1)
            .Add(c => c.Changed, () => changes++));

        // Act
        var textBoxes = cut.FindComponents<RadzenTextBox>();

        textBoxes[2].Find("input").Change("Feedback DA");
        textBoxes[3].Find("input").Change("Feedback EN");

        // Assert
        Assert.Equal("Feedback DA", answer.Feedback);
        Assert.Equal("Feedback EN", answer.FeedbackEn);
        Assert.Equal(2, changes);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Render_GivenCorrectAnswer_DisablesUnchecking(bool isCorrect)
    {
        // Arrange

        // Act
        var cut = Render<QuizAnswerComponent>(parameter => parameter.Add(c => c.Answer,
            new QuizAnswerInputModel { IsCorrect = isCorrect }));

        // Assert
        Assert.Equal(isCorrect, cut.FindComponent<RadzenCheckBox<bool>>().Instance.Disabled);
    }

    [Fact]
    public void Remove_GivenPermissionToRemove_NotifiesParent()
    {
        // Arrange
        var removed = false;
        var cut = Render<QuizAnswerComponent>(parameter => parameter
            .Add(c => c.Answer, new QuizAnswerInputModel())
            .Add(c => c.CanRemove, true)
            .Add(c => c.Remove, () => removed = true));

        // Act
        cut.Find("button").Click();

        // Assert
        Assert.True(removed);
    }
}

namespace VidensVejen.Web.Tests.Games;

public class QuizQuestionComponentTests : BunitContext
{
    public QuizQuestionComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public void Edit_GivenQuestionText_UpdatesModelAndNotifiesParent()
    {
        // Arrange
        var model = new QuizQuestionInputModel();
        var calls = 0;
        var cut = Render<QuizQuestionComponent>(p => p.Add(c => c.Question, model).Add(c => c.Changed, () => calls++));

        // Act
        cut.FindComponents<RadzenTextArea>()[0].Find("textarea").Change("Hvor?");
        cut.FindComponents<RadzenTextArea>()[1].Find("textarea").Change("Where?");

        // Assert
        Assert.Equal("Hvor?", model.Text);
        Assert.Equal("Where?", model.TextEn);
        Assert.Equal(2, calls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Render_GivenRemovalPermission_SetsDeleteButtonState(bool canRemove)
    {
        // Act
        var cut = Render<QuizQuestionComponent>(p => p.Add(c => c.Question, new QuizQuestionInputModel())
            .Add(c => c.CanRemove, canRemove));

        // Assert
        Assert.Equal(!canRemove, cut.FindAll("button").Single(b => b.TextContent.Contains("Slet spørgsmål")).HasAttribute("disabled"));
    }

    [Fact]
    public async Task Answers_GivenCancelledDialog_PreservesOriginalAnswers()
    {
        // Arrange
        var model = new QuizQuestionInputModel();
        model.Answers[0].Text = "Original";
        var cut = Render<QuizQuestionComponent>(p => p.Add(c => c.Question, model));
        var dialog = Services.GetRequiredService<DialogService>();
        List<QuizAnswerInputModel>? draft = null;
        dialog.OnOpen += (_, _, parameters, _) => draft = (List<QuizAnswerInputModel>)parameters[nameof(QuizAnswersDialogComponent.Answers)]!;

        // Act
        var opening = cut.FindAll("button").Single(b => b.TextContent.Contains("Svarmuligheder")).ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
        cut.WaitForAssertion(() => Assert.NotNull(draft));
        draft![0].Text = "Unsaved";
        await cut.InvokeAsync(() => dialog.Close());
        await opening;

        // Assert
        Assert.Equal("Original", model.Answers[0].Text);
    }
}

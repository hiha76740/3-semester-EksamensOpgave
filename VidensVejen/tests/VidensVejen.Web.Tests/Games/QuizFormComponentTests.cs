namespace VidensVejen.Web.Tests.Games;

public class QuizFormComponentTests : BunitContext
{
    public QuizFormComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Theory]
    [InlineData("Vertikalt")]
    [InlineData("Horisontalt")]
    public async Task Preview_GivenClick_OpensDialogWithCurrentLayoutAndUnsavedContent(string layout)
    {
        // Arrange
        var model = new QuizInputModel { Title = "Ugemt quiz", Instruction = "Vælg svar", QuizLayout = layout };
        var cut = Render<QuizFormComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.FormTitle, "Quiz").Add(c => c.Exhibitions, []).Add(c => c.ResetCallback, () => { }));
        var dialog = Services.GetRequiredService<DialogService>();
        Type? openedType = null;
        Dictionary<string, object?>? values = null;
        dialog.OnOpen += (_, type, parameters, _) => { openedType = type; values = parameters; };
        Assert.Empty(cut.FindComponents<QuizDraftPreviewComponent>());

        // Act
        var opening = cut.FindComponents<RadzenButton>().Single(b => b.Instance.Text == "Vis kiosk-preview")
            .Find("button").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
        cut.WaitForAssertion(() => Assert.NotNull(values));
        await cut.InvokeAsync(() => dialog.Close());
        await opening;

        // Assert
        Assert.Equal(typeof(QuizDraftPreviewComponent), openedType);
        Assert.Equal(layout, values![nameof(QuizDraftPreviewComponent.Layout)]);
        Assert.Equal("Ugemt quiz", values[nameof(QuizDraftPreviewComponent.Title)]);
        Assert.Equal("Vælg svar", values[nameof(QuizDraftPreviewComponent.Instruction)]);
        Assert.Same(model.Questions[0], values[nameof(QuizDraftPreviewComponent.Question)]);
    }

    [Fact]
    public void Render_GivenBusy_DisablesPreview()
    {
        // Act
        var cut = Render<QuizFormComponent>(p => p.Add(c => c.Model, new QuizInputModel())
            .Add(c => c.FormTitle, "Quiz").Add(c => c.Exhibitions, []).Add(c => c.ResetCallback, () => { })
            .Add(c => c.IsBusy, true));

        // Assert
        Assert.True(cut.FindComponents<RadzenButton>().Single(b => b.Instance.Text == "Vis kiosk-preview").Instance.Disabled);
    }
}

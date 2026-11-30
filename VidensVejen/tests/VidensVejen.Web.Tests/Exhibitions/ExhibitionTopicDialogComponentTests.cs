namespace VidensVejen.Web.Tests.Exhibitions;

public class ExhibitionTopicDialogComponentTests : BunitContext
{
    public ExhibitionTopicDialogComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public async Task Save_GivenEditedContent_ClosesWithUpdatedModel()
    {
        // Arrange
        var model = new ExhibitionTopicInputModel();
        _ = Services.GetRequiredService<DialogService>().OpenAsync<ExhibitionTopicDialogComponent>("Test");
        object? closed = null;
        Services.GetRequiredService<DialogService>().OnClose += value => closed = value;
        var cut = Render<ExhibitionTopicDialogComponent>(p => p.Add(c => c.Model, model).Add(c => c.SubjectTitle, "Affald"));
        cut.FindComponents<RadzenTextBox>()[0].Find("input").Change("Titel");
        cut.FindComponents<RadzenTextArea>()[0].Find("textarea").Change("Beskrivelse");
        cut.FindAll("input[type=color]")[0].Change("#123456");

        // Act
        await cut.InvokeAsync(() => cut.FindComponent<RadzenTemplateForm<ExhibitionTopicInputModel>>().Instance.Submit.InvokeAsync(model));

        // Assert
        Assert.Same(model, closed);
        Assert.Equal("Titel", model.Title);
        Assert.Equal("Beskrivelse", model.Description);
        Assert.Equal("#123456", model.ButtonColor);
    }

    [Fact]
    public void Cancel_GivenClick_ClosesWithoutResult()
    {
        // Arrange
        _ = Services.GetRequiredService<DialogService>().OpenAsync<ExhibitionTopicDialogComponent>("Test");
        var called = false;
        var result = new object();
        Services.GetRequiredService<DialogService>().OnClose += value => { called = true; result = value; };
        var cut = Render<ExhibitionTopicDialogComponent>(p => p.Add(c => c.Model, new ExhibitionTopicInputModel()));

        // Act
        cut.FindAll("button").Single(b => b.TextContent.Contains("Annullér")).Click();

        // Assert
        Assert.True(called);
        Assert.Null(result);
    }
}

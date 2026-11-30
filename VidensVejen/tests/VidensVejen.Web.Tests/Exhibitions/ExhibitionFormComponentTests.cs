namespace VidensVejen.Web.Tests.Exhibitions;

public class ExhibitionFormComponentTests : BunitContext
{
    public ExhibitionFormComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        Services.AddSingleton(Mock.Of<IQuizService>());
    }

    [Fact]
    public void Save_GivenClick_SendsSameModel()
    {
        // Arrange
        var model = new ExhibitionInputModel { Subjects = [] };
        ExhibitionInputModel? saved = null;
        var cut = Render<ExhibitionFormComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.SubmitButtonText, "Publicér").Add(c => c.CanSaveDraft, true)
            .Add(c => c.SaveDraftCallback, value => saved = value));

        // Act
        cut.FindAll("button").Single(b => b.TextContent.Contains("Gem kladde")).Click();

        // Assert
        Assert.Same(model, saved);
    }

    [Theory]
    [InlineData(true, false, 1)]
    [InlineData(false, false, 0)]
    [InlineData(true, true, 0)]
    public async Task Submit_GivenPermissionAndBusyState_OnlyPublishesWhenAllowed(bool allowed, bool busy, int expected)
    {
        // Arrange
        var calls = 0;
        var model = new ExhibitionInputModel { Subjects = [] };
        var cut = Render<ExhibitionFormComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.SubmitButtonText, "Publicér").Add(c => c.CanPublish, allowed)
            .Add(c => c.IsBusy, busy).Add(c => c.SubmitCallback, _ => calls++));

        // Act
        await cut.InvokeAsync(() => cut.FindComponent<RadzenTemplateForm<ExhibitionInputModel>>().Instance.Submit.InvokeAsync(model));

        // Assert
        Assert.Equal(expected, calls);
    }

    [Fact]
    public async Task Edit_GivenFontSelection_UpdatesModel()
    {
        // Arrange
        var model = new ExhibitionInputModel { Subjects = [], FontKey = "" };
        var cut = Render<ExhibitionFormComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.SubmitButtonText, "Publicér").Add(c => c.CanSaveDraft, true));
        Assert.Equal("system", model.FontKey);

        // Act
        await cut.InvokeAsync(() => cut.FindComponent<RadzenDropDown<string>>().Instance.ValueChanged.InvokeAsync("Georgia"));

        // Assert
        Assert.Equal("Georgia", model.FontKey);
        Assert.Contains("font-family: Georgia", cut.Markup);
    }

    [Fact]
    public void Render_GivenReadOnly_HidesInputsAndShowsImageStatus()
    {
        // Arrange
        var model = new ExhibitionInputModel { Subjects = [], ExhibitionName = "Affald", FontKey = "Georgia" };

        // Act
        var cut = Render<ExhibitionFormComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.SubmitButtonText, "Publicér").Add(c => c.HasMascotImage, true));

        // Assert
        Assert.Empty(cut.FindAll("input"));
        Assert.Contains("Maskotbillede er gemt.", cut.Markup);
        Assert.Contains("Rammebillede mangler.", cut.Markup);
        Assert.Contains("Georgia", cut.Markup);
    }

    [Theory]
    [InlineData(true, "maskot.png", true)]
    [InlineData(false, "ramme.JPG", true)]
    [InlineData(true, "maskot.txt", false)]
    [InlineData(false, "ramme.svg", false)]
    public void Upload_GivenFileExtension_OnlyAcceptsSupportedImages(bool mascot, string name, bool accepted)
    {
        // Arrange
        var model = new ExhibitionInputModel { Subjects = [] };
        var cut = Render<ExhibitionFormComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.SubmitButtonText, "Publicér").Add(c => c.CanSaveDraft, true));
        var file = InputFileContent.CreateFromText("image", name);

        // Act
        cut.FindComponents<InputFile>()[mascot ? 0 : 1].UploadFiles(file);

        // Assert
        Assert.Equal(accepted, (mascot ? model.MascotFile : model.FrameFile) != null);
        if (!accepted)
        {
            Assert.Contains("Vælg en PNG- eller JPG-fil.", cut.Markup);
        }
    }
    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 0)]
    [InlineData(true, 5242881)]
    [InlineData(false, 5242881)]
    public void Upload_GivenEmptyOrOversizedImage_RejectsFile(bool mascot, int length)
    {
        // Arrange
        var model = new ExhibitionInputModel { Subjects = [] };
        var cut = Render<ExhibitionFormComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.SubmitButtonText, "Publicér").Add(c => c.CanSaveDraft, true));
        var file = InputFileContent.CreateFromBinary(new byte[length], "image.png");

        // Act
        cut.FindComponents<InputFile>()[mascot ? 0 : 1].UploadFiles(file);

        // Assert
        Assert.Null(model.MascotFile);
        Assert.Null(model.FrameFile);
        Assert.Contains("Vælg et billede på højst 5 MB.", cut.Markup);
    }
    [Fact]
    public void Preview_GivenClick_SendsUnsavedModelWithoutSaving()
    {
        // Arrange
        var model = new ExhibitionInputModel { Subjects = [], ExhibitionName = "Ugemt navn" };
        ExhibitionInputModel? preview = null;
        var saves = 0;
        var cut = Render<ExhibitionFormComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.SubmitButtonText, "Publicér").Add(c => c.CanSaveDraft, true)
            .Add(c => c.PreviewCallback, value => preview = value).Add(c => c.SaveDraftCallback, _ => saves++));

        // Act
        cut.FindComponents<RadzenButton>().Single(b => b.Instance.Text == "Vis kiosk-preview").Find("button").Click();

        // Assert
        Assert.Same(model, preview);
        Assert.Equal(0, saves);
    }
}

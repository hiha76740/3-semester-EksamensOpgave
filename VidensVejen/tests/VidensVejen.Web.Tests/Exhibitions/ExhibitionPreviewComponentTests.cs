namespace VidensVejen.Web.Tests.Exhibitions;

public class ExhibitionPreviewComponentTests : BunitContext
{
    private readonly Mock<IImageService> _images = new();
    private readonly Mock<IQuizService> _quizzes = new();

    public ExhibitionPreviewComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        Services.AddSingleton(_images.Object);
        Services.AddSingleton(_quizzes.Object);
        _images.Setup(s => s.GetUrlAsync(It.IsAny<Guid>())).ReturnsAsync("/image.png");
        _quizzes.Setup(s => s.GetPublishedForExhibitionAsync(It.IsAny<Guid>())).ReturnsAsync([]);
    }

    [Fact]
    public void Render_GivenUnsavedModel_UsesTitlesColorsFontAndSavedImages()
    {
        // Arrange
        var model = new ExhibitionInputModel
        {
            ExhibitionName = "Ugemt titel",
            ExhibitionNameEn = "Unsaved title",
            FontKey = "Georgia",
            Subjects = [new ExhibitionSubjectInputModel
            {
                Title = "Affald", TitleEn = "Waste", ButtonColor = "#123456", TextColor = "#ABCDEF"
            }]
        };
        var id = Guid.NewGuid();
        var mascotId = Guid.NewGuid();
        var frameId = Guid.NewGuid();

        // Act
        var cut = Render<ExhibitionPreviewComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.ExhibitionId, id).Add(c => c.MascotImageId, mascotId).Add(c => c.FrameImageId, frameId));

        // Assert
        var screen = cut.FindComponent<KioskScreen>().Instance;
        var menu = cut.FindComponent<KioskExhibitionMenu>().Instance;
        Assert.True(screen.Preview);
        Assert.Equal("Georgia", screen.FontKey);
        Assert.Equal("/image.png", screen.FrameUrl);
        Assert.Equal("Ugemt titel", menu.Exhibition.Title);
        Assert.Equal("#123456", Assert.Single(menu.Exhibition.Subjects).ButtonColor);
        Assert.Equal("#ABCDEF", menu.Exhibition.Subjects[0].TextColor);
        _images.Verify(s => s.GetUrlAsync(mascotId), Times.Once);
        _images.Verify(s => s.GetUrlAsync(frameId), Times.Once);
        _quizzes.Verify(s => s.GetPublishedForExhibitionAsync(id), Times.Once);
    }

    [Fact]
    public void Language_GivenEnglishSelection_UpdatesSharedScreenAndMenu()
    {
        // Arrange
        var model = new ExhibitionInputModel { ExhibitionName = "Byen", ExhibitionNameEn = "City", Subjects = [] };
        var cut = Render<ExhibitionPreviewComponent>(p => p.Add(c => c.Model, model));

        // Act
        cut.FindComponents<RadzenButton>().Single(b => b.Instance.Text == "English").Find("button").Click();

        // Assert
        Assert.True(cut.FindComponent<KioskScreen>().Instance.English);
        Assert.True(cut.FindComponent<KioskExhibitionMenu>().Instance.English);
        Assert.Equal("en", cut.Find("main").GetAttribute("lang"));
        Assert.Contains("City", cut.Markup);
    }

    [Theory]
    [InlineData("new.PNG", "image/png")]
    [InlineData("new.jpg", "image/jpeg")]
    public void Render_GivenLocalFiles_PreviewsWithoutUploadingOrFetchingSavedImages(string filename, string contentType)
    {
        // Arrange
        var file = new Mock<IBrowserFile>();
        file.SetupGet(f => f.Name).Returns(filename);
        file.Setup(f => f.OpenReadStream(ExhibitionInputModel.MaxThemeFileSize, It.IsAny<CancellationToken>()))
            .Returns(() => new MemoryStream([1, 2, 3]));
        var model = new ExhibitionInputModel { Subjects = [], MascotFile = file.Object, FrameFile = file.Object };

        // Act
        var cut = Render<ExhibitionPreviewComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.MascotImageId, Guid.NewGuid()).Add(c => c.FrameImageId, Guid.NewGuid()));

        // Assert
        var expected = $"data:{contentType};base64,AQID";
        Assert.Equal(expected, cut.FindComponent<KioskScreen>().Instance.FrameUrl);
        Assert.Equal(expected, cut.FindComponent<KioskExhibitionMenu>().Instance.MascotUrl);
        _images.VerifyNoOtherCalls();
    }

    [Fact]
    public void Render_GivenImageAndQuizFailures_ShowsWarningAndPreservesPreview()
    {
        // Arrange
        _images.Setup(s => s.GetUrlAsync(It.IsAny<Guid>())).ThrowsAsync(new HttpRequestException("Unavailable"));
        _quizzes.Setup(s => s.GetPublishedForExhibitionAsync(It.IsAny<Guid>())).ThrowsAsync(new HttpRequestException("Unavailable"));
        var model = new ExhibitionInputModel { Subjects = [], ExhibitionName = "Affald" };

        // Act
        var cut = Render<ExhibitionPreviewComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.ExhibitionId, Guid.NewGuid()).Add(c => c.MascotImageId, Guid.NewGuid()));

        // Assert
        Assert.Contains("Nogle billeder eller quizzer kunne ikke hentes", cut.Markup);
        Assert.Single(cut.FindComponents<KioskScreen>());
        Assert.Equal("Affald", cut.FindComponent<KioskExhibitionMenu>().Instance.Exhibition.Title);
        Assert.Null(cut.FindComponent<KioskExhibitionMenu>().Instance.MascotUrl);
    }

    [Fact]
    public void Render_GivenNewExhibitionWithoutImages_DoesNotCallBackend()
    {
        // Act
        var cut = Render<ExhibitionPreviewComponent>(p => p.Add(c => c.Model, new ExhibitionInputModel { Subjects = [] }));

        // Assert
        Assert.Single(cut.FindComponents<KioskScreen>());
        _images.VerifyNoOtherCalls();
        _quizzes.VerifyNoOtherCalls();
    }
    [Fact]
    public void Load_GivenPendingImage_ShowsLoadingUntilImageArrives()
    {
        // Arrange
        var completion = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        _images.Setup(s => s.GetUrlAsync(It.IsAny<Guid>())).Returns(completion.Task);
        var cut = Render<ExhibitionPreviewComponent>(p => p.Add(c => c.Model, new ExhibitionInputModel { Subjects = [] })
            .Add(c => c.MascotImageId, Guid.NewGuid()));
        Assert.Contains("Indlæser forhåndsvisning", cut.Markup);

        // Act
        completion.SetResult("/loaded.png");

        // Assert
        cut.WaitForAssertion(() => Assert.Equal("/loaded.png", cut.FindComponent<KioskExhibitionMenu>().Instance.MascotUrl));
        Assert.DoesNotContain("Indlæser forhåndsvisning", cut.Markup);
    }

    [Fact]
    public void Render_GivenUnreadableLocalFile_ShowsWarningWithoutUploading()
    {
        // Arrange
        var file = new Mock<IBrowserFile>();
        file.Setup(f => f.OpenReadStream(ExhibitionInputModel.MaxThemeFileSize, It.IsAny<CancellationToken>()))
            .Throws(new IOException("Unreadable"));
        var model = new ExhibitionInputModel { Subjects = [], MascotFile = file.Object };

        // Act
        var cut = Render<ExhibitionPreviewComponent>(p => p.Add(c => c.Model, model));

        // Assert
        Assert.Contains("Nogle billeder eller quizzer kunne ikke hentes", cut.Markup);
        Assert.Null(cut.FindComponent<KioskExhibitionMenu>().Instance.MascotUrl);
        _images.VerifyNoOtherCalls();
    }
}

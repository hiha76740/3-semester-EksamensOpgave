namespace VidensVejen.Web.Tests.Exhibitions;

public class ExhibitionEditorComponentTests : BunitContext
{
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());
    private readonly Mock<IExhibitionService> _exhibitions = new();
    private readonly Mock<IExhibitionDraftService> _exhibitionsDraft = new();
    private readonly Mock<IQuizService> _quizzes = new();
    private readonly Mock<IImageService> _images = new();

    public ExhibitionEditorComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        // Replace bUnit's placeholders with the application's real authorization services.
        Services.RemoveAll<IAuthorizationService>();
        Services.RemoveAll<IAuthorizationPolicyProvider>();
        Services.AddBlazorAuthenticationDI();
        var authentication = new Mock<AuthenticationStateProvider>();
        authentication.Setup(a => a.GetAuthenticationStateAsync())
            .Returns(() => Task.FromResult(new AuthenticationState(_currentUser)));
        Services.AddSingleton(authentication.Object);
        Services.AddSingleton(_exhibitions.Object);
        Services.AddSingleton(_exhibitionsDraft.Object);
        Services.AddSingleton(_quizzes.Object);
        Services.AddSingleton(_images.Object);
        _quizzes.Setup(s => s.GetPublishedAsync()).ReturnsAsync([]);
    }

    [Theory]
    [InlineData("Exhibition.Read")]
    [InlineData("Exhibition.Publish")]
    public void Render_GivenNoEditPermissionAndNoDraft_DeniesCreation(string permission)
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, permission)], "Test"));

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<ExhibitionEditorComponent>());

        // Assert
        cut.WaitForAssertion(() => Assert.Contains("Du har ikke adgang", cut.Markup));
        _exhibitionsDraft.Verify(s => s.CreateDraftAsync(), Times.Never);
    }

    [Fact]
    public void CreatePage_GivenEditPermission_CreatesDraftAndNavigatesToEditor()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Exhibition.Edit")], "Test"));
        var id = Guid.NewGuid();
        _exhibitionsDraft.Setup(s => s.CreateDraftAsync()).ReturnsAsync(id);

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<CreateExhibition>());

        // Assert
        cut.WaitForAssertion(() =>
        {
            _exhibitionsDraft.Verify(s => s.CreateDraftAsync(), Times.Once);
            Assert.EndsWith($"exhibition/drafts/{id:D}", Services.GetRequiredService<NavigationManager>().Uri);
        });
    }

    [Fact]
    public async Task Save_GivenExistingDraft_SendsVersionAndKeepsReturnedVersion()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Exhibition.Edit")], "Test"));
        var id = Guid.NewGuid();
        var draft = new ExhibitionDraftResponse(id, "Draft", "Draft EN", Guid.NewGuid(), Guid.NewGuid(), "georgia", Guid.NewGuid(), [1],
            [new SubjectDraftResponse(Guid.NewGuid(), "Emne", "Subject", "emne", null, null,
                null, null, false, "#123456", "#ABCDEF", [])]);
        _exhibitionsDraft.Setup(s => s.GetDraftAsync(id)).ReturnsAsync(draft);
        UpdateExhibitionDraftRequest? request = null;
        _exhibitionsDraft.Setup(s => s.SaveDraftAsync(id, It.IsAny<UpdateExhibitionDraftRequest>()))
            .Callback<Guid, UpdateExhibitionDraftRequest>((_, value) => request = value).ReturnsAsync(new UpdateExhibitionDraftResponse([2]));
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<ExhibitionEditorComponent>(c => c.Add(x => x.ExistingDraftId,
             id)));
        var form = cut.FindComponent<ExhibitionFormComponent>().Instance;

        var inputSubject = form.Model.Subjects[0];
        inputSubject.Topics.Add(new ExhibitionTopicInputModel
        {
            Title = "Underemne",
            ButtonColor = "#654321",
            TextColor = "#FEDCBA"
        });

        // Act
        await cut.InvokeAsync(() => form.SaveDraftCallback.InvokeAsync(form.Model));

        // Assert
        Assert.NotNull(request);
        Assert.Equal(new byte[] { 1 }, request.RowVersion);
        Assert.Equal(draft.MascotImageId, request.MascotImageId);
        Assert.Equal(draft.FrameImageId, request.FrameImageId);
        Assert.Equal("georgia", request.FontKey);
        var subject = Assert.Single(request.SubjectDrafts);
        Assert.Equal("#123456", subject.ButtonColor);
        Assert.Equal("#ABCDEF", subject.TextColor);
        var topic = Assert.Single(subject.TopicDrafts);
        Assert.Equal("#654321", topic.ButtonColor);
        Assert.Equal("#FEDCBA", topic.TextColor);
        Assert.Equal(new byte[] { 2 }, form.Model.RowVersion);
        _exhibitionsDraft.Verify(s => s.CreateDraftAsync(), Times.Never);
        _exhibitionsDraft.Verify(s => s.SaveDraftAsync(id, It.IsAny<UpdateExhibitionDraftRequest>()), Times.Once);
    }

    [Fact]
    public void Render_GivenLoadFailure_ShowsErrorAndRetry()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Exhibition.Edit")], "Test"));
        var id = Guid.NewGuid();
        _exhibitionsDraft.Setup(s => s.GetDraftAsync(id)).ThrowsAsync(new HttpRequestException("Unavailable"));

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<ExhibitionEditorComponent>(c => c.Add(x => x.ExistingDraftId,
             id)));

        // Assert
        cut.WaitForAssertion(() =>
        {
            Assert.Contains("Kladden kunne ikke hentes", cut.Markup);
            Assert.Contains("Hent kladde", cut.Markup);
        });
    }

    [Fact]
    public async Task Publish_GivenRevision_PublishesRevisionWithUpdatedVersion()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Exhibition.Edit"), new Claim(CustomClaimTypes.Permission, "Exhibition.Publish")], "Test"));
        var id = Guid.NewGuid();
        var sourceId = Guid.NewGuid();
        var themeId = Guid.NewGuid();
        var quizId = Guid.NewGuid();
        var subject = new SubjectDraftResponse(Guid.NewGuid(), "Quiz", "Quiz EN", "quiz", "Beskrivelse",
             "Description", quizId, null, true, "#123456", "#FFFFFF", []);
        var draft = new ExhibitionDraftResponse(id, "Udstilling", "Exhibition", themeId, Guid.NewGuid(), "georgia", sourceId, [1], [subject]);
        _exhibitionsDraft.Setup(s => s.GetDraftAsync(id)).ReturnsAsync(draft);
        _exhibitionsDraft.Setup(s => s.SaveDraftAsync(id, It.IsAny<UpdateExhibitionDraftRequest>())).ReturnsAsync(new UpdateExhibitionDraftResponse([2]));
        PublishExhibitionRequest? request = null;
        _exhibitions.Setup(s => s.PublishRevisionAsync(id, It.IsAny<PublishExhibitionRequest>()))
            .Callback<Guid, PublishExhibitionRequest>((_, value) => request = value).Returns(Task.CompletedTask);
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<ExhibitionEditorComponent>(c => c.Add(x => x.ExistingDraftId,
             id)));
        var form = cut.FindComponent<ExhibitionFormComponent>().Instance;

        // Act
        var publication = cut.InvokeAsync(() => form.SubmitCallback.InvokeAsync(form.Model));
        cut.WaitForAssertion(() => _exhibitions.Verify(s => s.PublishRevisionAsync(id, It.IsAny<PublishExhibitionRequest>()), Times.Once));
        await cut.InvokeAsync(() => Services.GetRequiredService<DialogService>().Close(true));
        await publication;

        // Assert
        Assert.NotNull(request);
        Assert.Equal(id, request.Id);
        Assert.Equal(new byte[] { 2 }, request.RowVersion);
        Assert.Equal(themeId, request.MascotImageId);
        Assert.Equal(draft.FrameImageId, request.FrameImageId);
        Assert.Equal(draft.FontKey, request.FontKey);
        Assert.Equal(subject.ButtonColor, request.Subjects[0].ButtonColor);
        Assert.Equal(subject.TextColor, request.Subjects[0].TextColor);
        Assert.Equal(quizId, Assert.Single(request.Subjects).QuizId);
        Assert.Empty(request.Subjects[0].Topics);
        Assert.EndsWith("exhibitions", Services.GetRequiredService<NavigationManager>().Uri);
        _exhibitions.Verify(s => s.PublishAsync(It.IsAny<PublishExhibitionRequest>()), Times.Never);
    }

    [Fact]
    public async Task Publish_GivenRevision_KeepsFormWhenSavingConflicts()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Exhibition.Edit"), new Claim(CustomClaimTypes.Permission, "Exhibition.Publish")], "Test"));
        var id = Guid.NewGuid();
        var sourceId = Guid.NewGuid();
        var themeId = Guid.NewGuid();
        var quizId = Guid.NewGuid();
        var subject = new SubjectDraftResponse(Guid.NewGuid(), "Quiz", "Quiz EN", "quiz", "Beskrivelse",
             "Description", quizId, null, true, "#123456", "#FFFFFF", []);
        var draft = new ExhibitionDraftResponse(id, "Udstilling", "Exhibition", themeId, Guid.NewGuid(), "georgia", sourceId, [1], [subject]);
        _exhibitionsDraft.Setup(s => s.GetDraftAsync(id)).ReturnsAsync(draft);
        _exhibitionsDraft.Setup(s => s.SaveDraftAsync(id, It.IsAny<UpdateExhibitionDraftRequest>()))
            .ThrowsAsync(new HttpRequestException("Conflict", null, HttpStatusCode.Conflict));
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<ExhibitionEditorComponent>(c => c.Add(x => x.ExistingDraftId,
             id)));
        var form = cut.FindComponent<ExhibitionFormComponent>().Instance;

        // Act
        await cut.InvokeAsync(() => form.SubmitCallback.InvokeAsync(form.Model));

        // Assert
        _exhibitions.Verify(s => s.PublishRevisionAsync(It.IsAny<Guid>(), It.IsAny<PublishExhibitionRequest>()), Times.Never);
        Assert.Same(form.Model, cut.FindComponent<ExhibitionFormComponent>().Instance.Model);
        Assert.Equal("Udstilling", form.Model.ExhibitionName);
        Assert.Equal(new byte[] { 1 }, form.Model.RowVersion);
        Assert.Contains("Publiceringen kunne ikke bekræftes", cut.Markup);
        _exhibitions.Verify(s => s.PublishAsync(It.IsAny<PublishExhibitionRequest>()), Times.Never);
    }
    [Fact]
    public async Task Preview_GivenRevision_UsesSourceAndImagesWithoutSaving()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Exhibition.Edit")], "Test"));
        var draftId = Guid.NewGuid();
        var sourceId = Guid.NewGuid();
        var mascotId = Guid.NewGuid();
        var frameId = Guid.NewGuid();
        _exhibitionsDraft.Setup(s => s.GetDraftAsync(draftId)).ReturnsAsync(
            new ExhibitionDraftResponse(draftId, "Draft", "Draft EN", mascotId, frameId, "Georgia", sourceId, [1], []));
        var cut = Render<CascadingAuthenticationState>(p => p.AddChildContent<ExhibitionEditorComponent>(
            c => c.Add(x => x.ExistingDraftId, draftId)));
        var form = cut.FindComponent<ExhibitionFormComponent>().Instance;
        var dialog = Services.GetRequiredService<DialogService>();
        Dictionary<string, object?>? values = null;
        dialog.OnOpen += (_, _, parameters, _) => values = parameters;

        // Act
        var opening = cut.InvokeAsync(() => form.PreviewCallback.InvokeAsync(form.Model));
        cut.WaitForAssertion(() => Assert.NotNull(values));
        await cut.InvokeAsync(() => dialog.Close());
        await opening;

        // Assert
        Assert.Same(form.Model, values![nameof(ExhibitionPreviewComponent.Model)]);
        Assert.Equal(sourceId, values[nameof(ExhibitionPreviewComponent.ExhibitionId)]);
        Assert.Equal(mascotId, values[nameof(ExhibitionPreviewComponent.MascotImageId)]);
        Assert.Equal(frameId, values[nameof(ExhibitionPreviewComponent.FrameImageId)]);
        _exhibitionsDraft.Verify(s => s.SaveDraftAsync(It.IsAny<Guid>(), It.IsAny<UpdateExhibitionDraftRequest>()), Times.Never);
        _images.Verify(s => s.UploadImage(It.IsAny<IBrowserFile>(), It.IsAny<long>()), Times.Never);
    }
}

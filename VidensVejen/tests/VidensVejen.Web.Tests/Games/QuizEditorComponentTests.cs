namespace VidensVejen.Web.Tests.Games;

public class QuizEditorComponentTests : BunitContext
{
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());
    private readonly Mock<IExhibitionService> _exhibitions = new();
    private readonly Mock<IQuizService> _quizzes = new();

    public QuizEditorComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        Services.RemoveAll<IAuthorizationService>();
        Services.RemoveAll<IAuthorizationPolicyProvider>();
        Services.AddBlazorAuthenticationDI();
        var authentication = new Mock<AuthenticationStateProvider>();
        authentication.Setup(a => a.GetAuthenticationStateAsync())
            .Returns(() => Task.FromResult(new AuthenticationState(_currentUser)));
        Services.AddSingleton(authentication.Object);
        Services.AddSingleton(_exhibitions.Object);
        Services.AddSingleton(_quizzes.Object);
        _exhibitions.Setup(s => s.GetAllNamesAsync()).ReturnsAsync([]);
    }

    private static QuizDraftResponse Draft(Guid id, byte version)
    {
        return new QuizDraftResponse(id, "Quiz", "Quiz EN", Guid.NewGuid(), "Vertikalt", null, null, [], "Instructions", "Instructions EN", [version]);
    }

    [Theory]
    [InlineData("Game.Read")]
    [InlineData("Game.Publish")]
    public void Render_GivenNoEditPermissionAndNoDraft_DeniesCreation(string permission)
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, permission)], "Test"));

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<QuizEditorComponent>());

        // Assert
        cut.WaitForAssertion(() => Assert.Contains("Du har ikke adgang", cut.Markup));
        _quizzes.VerifyNoOtherCalls();
    }

    [Fact]
    public void Render_GivenEditPermission_CreatesDraftAndLoadsItsVersion()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Game.Edit")], "Test"));
        var id = Guid.NewGuid();
        _quizzes.Setup(s => s.CreateDraftAsync()).ReturnsAsync(id);
        _quizzes.Setup(s => s.GetDraftAsync(id)).ReturnsAsync(Draft(id, 1));

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<CreateQuiz>());

        // Assert
        cut.WaitForAssertion(() =>
        {
            _quizzes.Verify(s => s.CreateDraftAsync(), Times.Once);
            Assert.Equal(new byte[] { 1 }, cut.FindComponent<QuizFormComponent>().Instance.Model.RowVersion);
        });
    }

    [Fact]
    public void Render_GivenPublishPermissionAndExistingDraft_ShowsReadOnlyPublication()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Game.Publish")], "Test"));
        var id = Guid.NewGuid();
        _quizzes.Setup(s => s.GetDraftAsync(id)).ReturnsAsync(Draft(id, 1));

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<QuizEditorComponent>(c => c.Add(x => x.ExistingDraftId, id)));

        // Assert
        cut.WaitForAssertion(() =>
        {
            Assert.Empty(cut.FindComponents<QuizFormComponent>());
            Assert.Contains("Instructions", cut.Markup);
            Assert.Contains(cut.FindAll("button"), b => b.TextContent.Contains("Publicér"));
        });
        _quizzes.Verify(s => s.CreateDraftAsync(), Times.Never);
    }

    [Fact]
    public async Task Save_GivenExistingDraft_SendsOriginalVersionAndReloadsNewVersion()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Game.Edit")], "Test"));
        var id = Guid.NewGuid();
        _quizzes.SetupSequence(s => s.GetDraftAsync(id)).ReturnsAsync(Draft(id, 1)).ReturnsAsync(Draft(id, 2));
        UpdateQuizDraftRequest? request = null;
        _quizzes.Setup(s => s.SaveDraftAsync(id, It.IsAny<UpdateQuizDraftRequest>()))
            .Callback<Guid, UpdateQuizDraftRequest>((_, value) => request = value).Returns(Task.CompletedTask);
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<QuizEditorComponent>(c => c.Add(x => x.ExistingDraftId, id)));
        var form = cut.FindComponent<QuizFormComponent>().Instance;

        // Act
        await cut.InvokeAsync(() => form.SaveDraftCallback.InvokeAsync(form.Model));

        // Assert
        Assert.NotNull(request);
        Assert.Equal(new byte[] { 1 }, request.RowVersion);
        Assert.Equal(new byte[] { 2 }, form.Model.RowVersion);
        _quizzes.Verify(s => s.SaveDraftAsync(id, It.IsAny<UpdateQuizDraftRequest>()), Times.Once);
        _quizzes.Verify(s => s.GetDraftAsync(id), Times.Exactly(2));
    }

    [Fact]
    public async Task Publish_GivenIncompleteQuiz_ShowsValidationWithoutCallingBackend()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Game.Edit"), new Claim(CustomClaimTypes.Permission, "Game.Publish")], "Test"));
        var id = Guid.NewGuid();
        _quizzes.Setup(s => s.GetDraftAsync(id)).ReturnsAsync(Draft(id, 1));
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<QuizEditorComponent>(c => c.Add(x => x.ExistingDraftId, id)));
        var form = cut.FindComponent<QuizFormComponent>().Instance;
        form.Model.Questions.Clear();

        // Act
        await cut.InvokeAsync(() => form.SubmitCallback.InvokeAsync(form.Model));

        // Assert
        Assert.Contains("mindst ét spørgsmål", cut.Markup);
        _quizzes.Verify(s => s.PublishAsync(It.IsAny<Guid>(), It.IsAny<PublishQuizRequest>()), Times.Never);
    }

    [Fact]
    public async Task Publish_GivenValidQuiz_SendsChoicesFeedbackAndDraftVersion()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Game.Edit"), new Claim(CustomClaimTypes.Permission, "Game.Publish")], "Test"));
        var id = Guid.NewGuid();
        _quizzes.Setup(s => s.GetDraftAsync(id)).ReturnsAsync(Draft(id, 7));
        PublishQuizRequest? request = null;
        _quizzes.Setup(s => s.PublishAsync(id, It.IsAny<PublishQuizRequest>()))
            .Callback<Guid, PublishQuizRequest>((_, value) => request = value)
            .ReturnsAsync(new QuizIdResponse(Guid.NewGuid()));
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<QuizEditorComponent>(c => c.Add(x => x.ExistingDraftId, id)));
        var form = cut.FindComponent<QuizFormComponent>().Instance;
        var question = new QuizQuestionInputModel { Text = "Spørgsmål", TextEn = "Question" };
        question.Answers.Clear();
        question.Answers.Add(new QuizAnswerInputModel { Text = "Ja", TextEn = "Yes", IsCorrect = true, Feedback = "Korrekt", FeedbackEn = "Correct" });
        question.Answers.Add(new QuizAnswerInputModel { Text = "Nej", TextEn = "No", IsCorrect = false, Feedback = "Forkert", FeedbackEn = "Incorrect" });
        form.Model.Questions.Clear();
        form.Model.Questions.Add(question);

        // Act
        await cut.InvokeAsync(() => form.SubmitCallback.InvokeAsync(form.Model));

        // Assert
        Assert.NotNull(request);
        Assert.Equal(id, request.DraftId);
        Assert.Equal(new byte[] { 7 }, request.DraftRowVersion);
        Assert.Equal(form.Model.Title, request.Title);
        Assert.Equal(form.Model.InstructionEn, request.InstructionEn);
        var savedQuestion = Assert.Single(request.Questions);
        Assert.Equal("Spørgsmål", savedQuestion.Text);
        Assert.Equal("Question", savedQuestion.TextEn);
        Assert.Equal(2, savedQuestion.Choices.Count);
        Assert.True(savedQuestion.Choices[0].CorrectAnswer);
        Assert.Equal("Korrekt", savedQuestion.Choices[0].Feedback);
        Assert.Equal("Correct", savedQuestion.Choices[0].FeedbackEn);
        Assert.False(savedQuestion.Choices[1].CorrectAnswer);
        Assert.Equal("Forkert", savedQuestion.Choices[1].Feedback);
        Assert.Equal("Incorrect", savedQuestion.Choices[1].FeedbackEn);
        _quizzes.Verify(s => s.PublishAsync(id, It.IsAny<PublishQuizRequest>()), Times.Once);
        Assert.Contains("Quizzen er publiceret", cut.Markup);
    }
}

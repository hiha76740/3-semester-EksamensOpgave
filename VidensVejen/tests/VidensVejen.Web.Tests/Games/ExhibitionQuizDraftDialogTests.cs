namespace VidensVejen.Web.Tests.Games;

public class ExhibitionQuizDraftDialogTests : BunitContext
{
    private readonly Mock<IQuizService> _quizzes = new();

    public ExhibitionQuizDraftDialogTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        Services.AddSingleton(_quizzes.Object);
    }

    [Fact]
    public void Render_GivenNewDraft_LocksExhibitionWithoutCreatingDraftYet()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var cut = Render<ExhibitionQuizDraftDialog>(p => p.Add(c => c.ExhibitionId, id).Add(c => c.ExhibitionName, "Affald"));

        // Assert
        var form = cut.FindComponent<QuizFormComponent>().Instance;
        Assert.Equal(id, form.Model.ExhibitionId);
        Assert.Equal("Affald", form.LockedExhibitionName);
        Assert.False(form.CanSubmit);
        _quizzes.VerifyNoOtherCalls();
    }

    [Fact]
    public void Load_GivenFailure_ShowsError()
    {
        // Arrange
        var id = Guid.NewGuid();
        _quizzes.Setup(s => s.GetDraftAsync(id)).ThrowsAsync(new HttpRequestException("Unavailable"));

        // Act
        var cut = Render<ExhibitionQuizDraftDialog>(p => p.Add(c => c.ExhibitionId, Guid.NewGuid())
            .Add(c => c.ExhibitionName, "Affald").Add(c => c.QuizDraftId, id));

        // Assert
        Assert.Contains("Quizkladden kunne ikke hentes.", cut.Markup);
        Assert.Empty(cut.FindComponents<QuizFormComponent>());
    }

    [Fact]
    public async Task Save_GivenExistingDraft_SendsVersionAndClosesWithId()
    {
        // Arrange
        var id = Guid.NewGuid();
        var exhibitionId = Guid.NewGuid();
        var draft = new QuizDraftResponse(id, "Quiz", "Quiz EN", exhibitionId, "Vertikalt", null, null, [], "Vælg", "Choose", [1]);
        _quizzes.Setup(s => s.GetDraftAsync(id)).ReturnsAsync(draft);
        _ = Services.GetRequiredService<DialogService>().OpenAsync<ExhibitionQuizDraftDialog>("Test");
        object? closed = null;
        Services.GetRequiredService<DialogService>().OnClose += value => closed = value;
        var cut = Render<ExhibitionQuizDraftDialog>(p => p.Add(c => c.ExhibitionId, exhibitionId)
            .Add(c => c.ExhibitionName, "Affald").Add(c => c.QuizDraftId, id));
        var form = cut.FindComponent<QuizFormComponent>().Instance;

        // Act
        await cut.InvokeAsync(() => form.SaveDraftCallback.InvokeAsync(form.Model));

        // Assert
        _quizzes.Verify(s => s.SaveDraftAsync(id, It.Is<UpdateQuizDraftRequest>(r =>
            r.RowVersion.SequenceEqual(new byte[] { 1 }) && r.ExhibitionId == exhibitionId)), Times.Once);
        Assert.Equal(id, Assert.IsType<Guid>(closed));
        _quizzes.Verify(s => s.CreateDraftAsync(), Times.Never);
    }
}

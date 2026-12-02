namespace VidensVejen.Kiosk.Web.Tests;

public class HomeTests : BunitContext
{
    private readonly Mock<IExhibitionService> _exhibitions = new();
    private readonly Mock<IGameService> _games = new();
    private readonly Mock<IImageService> _images = new();
    private readonly Mock<IStatisticsService> _statistics = new();
    private readonly ExhibitionResponse _exhibition;
    private readonly QuizResponse _quiz;
    private readonly StartSessionResponse _session;

    public HomeTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        Services.AddSingleton(_exhibitions.Object);
        Services.AddSingleton(_games.Object);
        Services.AddSingleton(_images.Object);
        Services.AddSingleton(_statistics.Object);
        var exhibition = KioskTestData.Exhibition();
        _quiz = KioskTestData.Quiz(exhibition.Id);
        _exhibition = exhibition with { Subjects = [.. exhibition.Subjects, exhibition.Subjects[0] with { QuizId = _quiz.Id }] };
        _session = KioskTestData.Session(_quiz);
        _exhibitions.Setup(s => s.GetNamesAsync()).ReturnsAsync(
            [new ExhibitionNameResponse(_exhibition.Id, _exhibition.Title, [])]);
        _exhibitions.Setup(s => s.GetAsync(_exhibition.Id)).ReturnsAsync(_exhibition);
        _games.Setup(s => s.GetQuizAsync(_quiz.Id)).ReturnsAsync(_quiz);
        _games.Setup(s => s.StartAsync(_quiz.Id)).ReturnsAsync(_session);
        _games.Setup(s => s.AnswerAsync(_session.SessionId, It.IsAny<AnswerQuestionRequest>()))
            .ReturnsAsync(new AnswerResultResponse(true, "Ja", "Yes", "Glas", "Glass"));
        _games.Setup(s => s.FinishAsync(_session.SessionId)).ReturnsAsync(new SessionScoreResponse(1, 1, 100));
        _statistics.Setup(s => s.GetAverageAsync(_quiz.Id)).ReturnsAsync(new QuizAverageResponse(_quiz.Id, 60, 5));
        _images.Setup(s => s.GetUrlAsync(_exhibition.MascotImageId)).ReturnsAsync("/mascot.png");
        _images.Setup(s => s.GetUrlAsync(_exhibition.FrameImageId)).ReturnsAsync("/frame.png");
    }

    [Fact]
    public async Task Open_GivenExhibition_LoadsQuizAndImages()
    {
        // Arrange
        var cut = Render<Home>();

        // Act
        await cut.InvokeAsync(() => cut.FindComponent<ExhibitionListComponent>().Instance.Open.InvokeAsync(_exhibition.Id));

        // Assert
        Assert.Equal(_exhibition, cut.FindComponent<ExhibitionMenuComponent>().Instance.Exhibition);
        Assert.Equal("/mascot.png", cut.FindComponent<ExhibitionMenuComponent>().Instance.MascotUrl);
        Assert.Equal("/frame.png", cut.Find("img.kiosk-frame").GetAttribute("src"));
        _games.Verify(s => s.GetQuizAsync(_quiz.Id), Times.Once);
        _games.Verify(s => s.GetQuizzesAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Open_GivenImageFailure_StillShowsExhibition()
    {
        // Arrange
        _images.Setup(s => s.GetUrlAsync(It.IsAny<Guid>())).ThrowsAsync(new HttpRequestException("Unavailable"));
        var cut = Render<Home>();

        // Act
        await cut.InvokeAsync(() => cut.FindComponent<ExhibitionListComponent>().Instance.Open.InvokeAsync(_exhibition.Id));

        // Assert
        Assert.Single(cut.FindComponents<ExhibitionMenuComponent>());
        Assert.Null(cut.FindComponent<ExhibitionMenuComponent>().Instance.MascotUrl);
        Assert.Empty(cut.FindAll("img.kiosk-frame"));
    }

    [Fact]
    public async Task Load_GivenFailure_CanRetry()
    {
        // Arrange
        _exhibitions.SetupSequence(s => s.GetNamesAsync())
            .ThrowsAsync(new HttpRequestException("Unavailable"))
            .ReturnsAsync([new ExhibitionNameResponse(_exhibition.Id, _exhibition.Title, [])]);
        var cut = Render<Home>();
        Assert.Contains("Kunne ikke gennemføre handlingen", cut.Markup);

        // Act
        await cut.InvokeAsync(cut.FindComponent<ExhibitionListComponent>().Instance.Reload.InvokeAsync);

        // Assert
        Assert.DoesNotContain("Kunne ikke gennemføre handlingen", cut.Markup);
        Assert.Single(cut.FindComponent<ExhibitionListComponent>().Instance.Items);
    }

    [Fact]
    public async Task Navigate_GivenTopic_CanGoBackAndHome()
    {
        // Arrange
        var cut = Render<Home>();
        await cut.InvokeAsync(() => cut.FindComponent<ExhibitionListComponent>().Instance.Open.InvokeAsync(_exhibition.Id));
        await cut.InvokeAsync(() => cut.FindComponent<ExhibitionMenuComponent>().Instance.OpenSubject.InvokeAsync(_exhibition.Subjects[0]));

        // Act
        await cut.InvokeAsync(() => cut.FindComponent<SubjectComponent>().Instance.OpenTopic.InvokeAsync(_exhibition.Subjects[0].Topics[0]));
        Assert.Single(cut.FindComponents<TopicComponent>());
        cut.FindAll("button").Single(b => b.TextContent.Contains("Tilbage")).Click();
        Assert.Single(cut.FindComponents<SubjectComponent>());
        cut.FindAll("button").Single(b => b.TextContent.Trim() == "Hjem").Click();

        // Assert
        Assert.Single(cut.FindComponents<ExhibitionMenuComponent>());
    }

    [Fact]
    public async Task Language_GivenExhibitionAndFlagClicks_SwitchesContentAndActiveFlag()
    {
        // Arrange
        var cut = Render<Home>();
        Assert.Empty(cut.FindAll(".kiosk-flag-picker"));
        await cut.InvokeAsync(() => cut.FindComponent<ExhibitionListComponent>().Instance.Open.InvokeAsync(_exhibition.Id));
        const string danish = "button.kiosk-flag-dk[aria-label='Dansk']";
        const string english = "button.kiosk-flag-gb[aria-label='English']";
        Assert.Equal("true", cut.Find(danish).GetAttribute("aria-pressed"));
        Assert.Equal("false", cut.Find(english).GetAttribute("aria-pressed"));

        // Act
        cut.Find(english).Click();

        // Assert
        Assert.Equal("en", cut.Find("main").GetAttribute("lang"));
        Assert.Contains("Waste city", cut.Markup);
        Assert.Equal("true", cut.Find(english).GetAttribute("aria-pressed"));
        Assert.Equal("false", cut.Find(danish).GetAttribute("aria-pressed"));

        // Act
        cut.Find(danish).Click();

        // Assert
        Assert.Equal("da", cut.Find("main").GetAttribute("lang"));
        Assert.Contains(_exhibition.Title, cut.Markup);
        Assert.Equal("true", cut.Find(danish).GetAttribute("aria-pressed"));
        Assert.Equal("false", cut.Find(english).GetAttribute("aria-pressed"));
    }

    [Fact]
    public async Task Complete_GivenLastAnswer_FinishesOnceAndShowsBackendResult()
    {
        // Arrange
        var cut = Render<Home>();
        await OpenQuizAsync(cut);
        await cut.InvokeAsync(cut.FindComponent<QuizIntroComponent>().Instance.Start.InvokeAsync);
        var question = cut.FindComponent<QuizQuestionComponent>().Instance;
        var request = new AnswerQuestionRequest(_session.Quiz.Questions[0].Id, 0);

        // Act
        await cut.InvokeAsync(() => question.Submit.InvokeAsync(request));
        await cut.InvokeAsync(() => question.Submit.InvokeAsync(request));
        await cut.InvokeAsync(cut.FindComponent<QuizQuestionComponent>().Instance.Next.InvokeAsync);

        // Assert
        var result = cut.FindComponent<QuizResultComponent>().Instance;
        Assert.Equal(100, result.Result.Percentage);
        Assert.Equal("Gennemsnit i dag: 60 %", result.AverageText);
        _games.Verify(s => s.AnswerAsync(_session.SessionId, request), Times.Once);
        _games.Verify(s => s.FinishAsync(_session.SessionId), Times.Once);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Complete_GivenMissingOrFailedStatistics_StillShowsResult(bool failed)
    {
        // Arrange
        if (failed)
        {
            _statistics.Setup(s => s.GetAverageAsync(_quiz.Id)).ThrowsAsync(new HttpRequestException("Unavailable"));
        }
        else
        {
            _statistics.Setup(s => s.GetAverageAsync(_quiz.Id)).ReturnsAsync(new QuizAverageResponse(_quiz.Id, 0, 0));
        }
        var cut = Render<Home>();
        await OpenQuizAsync(cut);
        await cut.InvokeAsync(cut.FindComponent<QuizIntroComponent>().Instance.Start.InvokeAsync);
        await cut.InvokeAsync(() => cut.FindComponent<QuizQuestionComponent>().Instance.Submit.InvokeAsync(
            new AnswerQuestionRequest(_session.Quiz.Questions[0].Id, 0)));

        // Act
        await cut.InvokeAsync(cut.FindComponent<QuizQuestionComponent>().Instance.Next.InvokeAsync);

        // Assert
        var result = cut.FindComponent<QuizResultComponent>().Instance;
        Assert.Equal(100, result.Result.Percentage);
        Assert.Equal(failed ? "Gæstegennemsnittet er ikke tilgængeligt." : "Intet gæstegennemsnit tilgængeligt.", result.AverageText);
    }

    [Fact]
    public async Task Start_GivenConcurrentClicks_OnlyStartsOneSession()
    {
        // Arrange
        var completion = new TaskCompletionSource<StartSessionResponse>(TaskCreationOptions.RunContinuationsAsynchronously);
        _games.Setup(s => s.StartAsync(_quiz.Id)).Returns(completion.Task);
        var cut = Render<Home>();
        await OpenQuizAsync(cut);
        var intro = cut.FindComponent<QuizIntroComponent>().Instance;

        // Act
        var first = cut.InvokeAsync(intro.Start.InvokeAsync);
        cut.WaitForAssertion(() => Assert.True(cut.FindComponent<QuizIntroComponent>().Instance.Busy));
        await cut.InvokeAsync(intro.Start.InvokeAsync);
        completion.SetResult(_session);
        await first;

        // Assert
        _games.Verify(s => s.StartAsync(_quiz.Id), Times.Once);
        Assert.Single(cut.FindComponents<QuizQuestionComponent>());
    }

    [Fact]
    public async Task Next_GivenAnotherQuestion_ResetsFeedbackWithoutFinishing()
    {
        // Arrange
        _session.Quiz.Questions.Add(new PlayQuestionResponse(Guid.NewGuid(), "Næste", "Next", [new PlayChoiceResponse(0, "Svar", "Answer")]));
        var cut = Render<Home>();
        await OpenQuizAsync(cut);
        await cut.InvokeAsync(cut.FindComponent<QuizIntroComponent>().Instance.Start.InvokeAsync);
        await cut.InvokeAsync(() => cut.FindComponent<QuizQuestionComponent>().Instance.Submit.InvokeAsync(
            new AnswerQuestionRequest(_session.Quiz.Questions[0].Id, 0)));

        // Act
        await cut.InvokeAsync(cut.FindComponent<QuizQuestionComponent>().Instance.Next.InvokeAsync);

        // Assert
        var question = cut.FindComponent<QuizQuestionComponent>().Instance;
        Assert.Equal(1, question.Index);
        Assert.Null(question.Answer);
        Assert.Equal(-1, question.Selected);
        _games.Verify(s => s.FinishAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Retry_GivenCompletedQuiz_StartsNewSession()
    {
        // Arrange
        var cut = Render<Home>();
        await OpenQuizAsync(cut);
        await cut.InvokeAsync(cut.FindComponent<QuizIntroComponent>().Instance.Start.InvokeAsync);
        await cut.InvokeAsync(() => cut.FindComponent<QuizQuestionComponent>().Instance.Submit.InvokeAsync(
            new AnswerQuestionRequest(_session.Quiz.Questions[0].Id, 0)));
        await cut.InvokeAsync(cut.FindComponent<QuizQuestionComponent>().Instance.Next.InvokeAsync);

        // Act
        await cut.InvokeAsync(cut.FindComponent<QuizResultComponent>().Instance.Retry.InvokeAsync);

        // Assert
        _games.Verify(s => s.StartAsync(_quiz.Id), Times.Exactly(2));
        Assert.Null(cut.FindComponent<QuizQuestionComponent>().Instance.Answer);
    }

    [Fact]
    public async Task Open_GivenExhibition_PassesFontToSharedScreen()
    {
        // Arrange
        var cut = Render<Home>();

        // Act
        await cut.InvokeAsync(() => cut.FindComponent<ExhibitionListComponent>().Instance.Open.InvokeAsync(_exhibition.Id));

        // Assert
        Assert.Equal(_exhibition.FontKey, cut.FindComponent<KioskScreen>().Instance.FontKey);
        Assert.Contains("Georgia, serif", cut.Find(".kiosk").GetAttribute("style"));
    }

    [Fact]
    public async Task Start_GivenHorizontalQuiz_UsesSharedAnswerLayout()
    {
        // Arrange
        var session = _session with { Quiz = _session.Quiz with { QuizLayout = "Horisontalt" } };
        _games.Setup(s => s.StartAsync(_quiz.Id)).ReturnsAsync(session);
        var cut = Render<Home>();
        await OpenQuizAsync(cut);

        // Act
        await cut.InvokeAsync(cut.FindComponent<QuizIntroComponent>().Instance.Start.InvokeAsync);

        // Assert
        Assert.Equal("Horisontalt", cut.FindComponent<KioskQuizAnswers>().Instance.Layout);
        Assert.Contains("quiz-answers-horizontal", cut.Find(".quiz-answers").ClassList);
    }

    private async Task OpenQuizAsync(IRenderedComponent<Home> cut)
    {
        await cut.InvokeAsync(() => cut.FindComponent<ExhibitionListComponent>().Instance.Open.InvokeAsync(_exhibition.Id));
        await cut.InvokeAsync(() => cut.FindComponent<ExhibitionMenuComponent>().Instance.OpenQuiz.InvokeAsync(_quiz));
    }
}

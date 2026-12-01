namespace VidensVejen.Kiosk.Web.Tests.Exhibitions;

public class ExhibitionMenuComponentTests : BunitContext
{
    public ExhibitionMenuComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public void Render_GivenThemeAndEnglish_ShowsTranslationColorsAndMascot()
    {
        // Arrange
        var exhibition = KioskTestData.Exhibition();

        // Act
        var cut = Render<ExhibitionMenuComponent>(p => p
            .Add(c => c.Exhibition, exhibition).Add(c => c.English, true)
            .Add(c => c.MascotUrl, "/mascot.png"));

        // Assert
        Assert.Contains("Waste city", cut.Markup);
        Assert.Contains("Waste", cut.Markup);
        Assert.Equal("/mascot.png", cut.Find("img").GetAttribute("src"));
        Assert.Contains("#654321", cut.Find("button").GetAttribute("style"));
        Assert.Contains("#ABCDEF", cut.Find("button").GetAttribute("style"));
    }

    [Fact]
    public void Click_GivenLinkedAndOldQuiz_ShowsOnlyLinkedQuizInSubjectOrder()
    {
        // Arrange
        var exhibition = KioskTestData.Exhibition();
        var quiz = KioskTestData.Quiz(exhibition.Id);
        var oldQuiz = quiz with { Id = Guid.NewGuid() };
        exhibition = exhibition with { Subjects = [.. exhibition.Subjects, exhibition.Subjects[0] with { QuizId = quiz.Id }] };
        SubjectResponse? selectedSubject = null;
        QuizResponse? selectedQuiz = null;
        var cut = Render<ExhibitionMenuComponent>(p => p
            .Add(c => c.Exhibition, exhibition).Add(c => c.Quizzes, [oldQuiz, quiz])
            .Add(c => c.OpenSubject, value => selectedSubject = value)
            .Add(c => c.OpenQuiz, value => selectedQuiz = value));

        // Act
        cut.FindAll("button")[0].Click();
        cut.FindAll("button")[1].Click();

        // Assert
        Assert.Equal(2, cut.FindAll("button").Count);
        Assert.Same(exhibition.Subjects[0], selectedSubject);
        Assert.Same(quiz, selectedQuiz);
        Assert.Equal("logo.png", cut.Find("img").GetAttribute("src"));
    }
}

namespace VidensVejen.Kiosk.Web.Tests.Games;

public class QuizQuestionComponentTests : BunitContext
{
    public QuizQuestionComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public void Answer_GivenChoice_SendsQuestionIdAndChoiceIndex()
    {
        // Arrange
        var quiz = KioskTestData.Session(KioskTestData.Quiz(Guid.NewGuid())).Quiz;
        AnswerQuestionRequest? sent = null;
        var cut = Render<QuizQuestionComponent>(p => p.Add(c => c.Quiz, quiz)
            .Add(c => c.Submit, request => sent = request));

        // Act
        cut.FindAll("button")[1].Click();

        // Assert
        Assert.NotNull(sent);
        Assert.Equal(quiz.Questions[0].Id, sent.QuestionId);
        Assert.Equal(1, sent.ChoiceIndex);
    }

    [Fact]
    public void Render_GivenWrongAnswer_ShowsFeedbackAndLocksChoices()
    {
        // Arrange
        var quiz = KioskTestData.Session(KioskTestData.Quiz(Guid.NewGuid())).Quiz;
        var calls = 0;
        var cut = Render<QuizQuestionComponent>(p => p.Add(c => c.Quiz, quiz)
            .Add(c => c.Selected, 1).Add(c => c.Answer, new AnswerResultResponse(false, "Prøv igen", "Try again", "Glas", "Glass"))
            .Add(c => c.Next, () => calls++));

        // Act
        cut.FindAll("button")[2].Click();

        // Assert
        Assert.Contains("Prøv igen", cut.Markup);
        Assert.Contains("Rigtigt svar:", cut.Markup);
        Assert.True(cut.FindAll("button")[0].HasAttribute("disabled"));
        Assert.True(cut.FindAll("button")[1].HasAttribute("disabled"));
        Assert.Contains("correct", cut.FindAll("button")[0].ClassList);
        Assert.Contains("wrong", cut.FindAll("button")[1].ClassList);
        Assert.Equal("Se resultat", cut.FindAll("button")[2].TextContent.Trim());
        Assert.Equal(1, calls);
    }

    [Fact]
    public void Render_GivenNoQuestions_ShowsEmptyMessage()
    {
        // Arrange
        var quiz = KioskTestData.Session(KioskTestData.Quiz(Guid.NewGuid())).Quiz with { Questions = [] };

        // Act
        var cut = Render<QuizQuestionComponent>(p => p.Add(c => c.Quiz, quiz).Add(c => c.English, true));

        // Assert
        Assert.Contains("This quiz has no questions.", cut.Markup);
        Assert.Empty(cut.FindAll("button"));
    }
}

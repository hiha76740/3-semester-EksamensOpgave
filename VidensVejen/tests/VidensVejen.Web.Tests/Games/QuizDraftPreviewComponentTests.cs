namespace VidensVejen.Web.Tests.Games;

public class QuizDraftPreviewComponentTests : BunitContext
{
    [Fact]
    public void Render_GivenEmptyContent_ShowsPlaceholders()
    {
        // Act
        var cut = Render<QuizDraftPreviewComponent>(p => p.Add(c => c.Question, new QuizQuestionInputModel()));

        // Assert
        Assert.Contains("Ny quiz", cut.Markup);
        Assert.Contains("Quizinstruktionen vises her.", cut.Markup);
        Assert.Contains("Dit første spørgsmål vises her.", cut.Markup);
        Assert.Contains("Svarmulighed", cut.Markup);
    }

    [Fact]
    public void Render_GivenContent_ShowsQuizAndAnswers()
    {
        // Arrange
        var question = new QuizQuestionInputModel { Text = "Hvor skal glas hen?" };
        question.Answers[0].Text = "Glascontainer";
        question.Answers[1].Text = "Papircontainer";

        // Act
        var cut = Render<QuizDraftPreviewComponent>(p => p.Add(c => c.Title, "Affald")
            .Add(c => c.Instruction, "Vælg svar").Add(c => c.Question, question));

        // Assert
        Assert.Contains("Hvor skal glas hen?", cut.Markup);
        Assert.Contains("Glascontainer", cut.Markup);
        Assert.Contains("Papircontainer", cut.Markup);
        Assert.DoesNotContain("Dit første spørgsmål vises her.", cut.Markup);
    }
}

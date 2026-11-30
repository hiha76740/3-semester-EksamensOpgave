using StatisticsService.DomainLib.Entities;

namespace StatisticsService.DomainLib.Tests;

public class GameResultTests
{
    [Theory]
    [InlineData(0, 4)]
    [InlineData(2, 4)]
    [InlineData(4, 4)]
    public void Create_GivenCompletedSession_PreservesStatisticsAndUsesSessionAsId(int correctCount, int totalCount)
    {
        // Arrange
        var sessionId = Guid.NewGuid();
        var quizId = Guid.NewGuid();
        var exhibitionId = Guid.NewGuid();
        var completedAt = DateTime.UtcNow;

        // Act
        var result = GameResult.Create(sessionId, quizId, "Quiz", exhibitionId, correctCount, totalCount, completedAt);

        // Assert
        Assert.Equal(sessionId, result.Id.Value);
        Assert.Equal(quizId, result.QuizId);
        Assert.Equal("Quiz", result.QuizTitle);
        Assert.Equal(exhibitionId, result.ExhibitionId);
        Assert.Equal(correctCount, result.CorrectCount);
        Assert.Equal(totalCount, result.TotalCount);
        Assert.Equal(completedAt, result.CompletedAt);
    }

    [Fact]
    public void Create_GivenDifferentSessionsForSameQuiz_CreatesSeparateResults()
    {
        // Arrange
        var quizId = Guid.NewGuid();
        var exhibitionId = Guid.NewGuid();
        var firstSession = Guid.NewGuid();
        var secondSession = Guid.NewGuid();
        var completedAt = DateTime.UtcNow;

        // Act
        var first = GameResult.Create(firstSession, quizId, "Quiz", exhibitionId, 1, 2, completedAt);
        var second = GameResult.Create(secondSession, quizId, "Quiz", exhibitionId, 2, 2, completedAt);

        // Assert
        Assert.Equal(firstSession, first.Id.Value);
        Assert.Equal(secondSession, second.Id.Value);
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(first.QuizId, second.QuizId);
    }
}

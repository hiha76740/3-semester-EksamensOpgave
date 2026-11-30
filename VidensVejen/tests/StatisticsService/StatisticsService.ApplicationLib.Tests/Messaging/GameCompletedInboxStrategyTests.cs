using System.Text.Json;
using Moq;
using StatisticsService.ApplicationLib.Messaging.Inbox.Strategies;
using StatisticsService.ApplicationLib.Repositories;
using StatisticsService.DomainLib.Entities;
using VidensVejen.ContractsLib.Events;

namespace StatisticsService.ApplicationLib.Tests.Messaging;

public class GameCompletedInboxStrategyTests
{
    [Fact]
    public async Task Apply_GivenEvent_MapsStatisticsWithoutSavingIndependently()
    {
        // Arrange
        var integrationEvent = new GameCompletedIntegrationEvent(Guid.NewGuid(), "game-completed",
            Guid.NewGuid(), Guid.NewGuid(), "Quiz", Guid.NewGuid(), 2, 3, DateTime.UtcNow);
        var repository = new Mock<IGameResultRepository>();
        GameResult? saved = null;
        repository.Setup(r => r.AddAsync(It.IsAny<GameResult>()))
            .Callback<GameResult>(result => saved = result).Returns(Task.CompletedTask);
        IInboxMessageStrategy strategy = new GameCompletedInboxStrategy(repository.Object);

        // Act
        await strategy.ApplyAsync(integrationEvent.EventId, JsonSerializer.Serialize(integrationEvent), CancellationToken.None);

        // Assert
        Assert.Equal(typeof(GameCompletedIntegrationEvent).FullName, strategy.EventType);
        Assert.NotNull(saved);
        Assert.Equal(integrationEvent.SessionId, saved.Id.Value);
        Assert.Equal(integrationEvent.QuizId, saved.QuizId);
        Assert.Equal(integrationEvent.QuizTitle, saved.QuizTitle);
        Assert.Equal(integrationEvent.ExhibitionId, saved.ExhibitionId);
        Assert.Equal(integrationEvent.CorrectCount, saved.CorrectCount);
        Assert.Equal(integrationEvent.TotalCount, saved.TotalCount);
        Assert.Equal(integrationEvent.CompletedAt, saved.CompletedAt);
        repository.Verify(r => r.AddAsync(saved), Times.Once);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("invalid JSON")]
    [InlineData("")]
    [InlineData("[]")]
    public async Task Apply_GivenInvalidContent_ThrowsWithoutAddingResult(string content)
    {
        // Arrange
        var repository = new Mock<IGameResultRepository>();
        IInboxMessageStrategy strategy = new GameCompletedInboxStrategy(repository.Object);

        // Act & Assert
        if (content == "null")
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => strategy.ApplyAsync(Guid.NewGuid(), content, CancellationToken.None));
        }
        else
        {
            await Assert.ThrowsAsync<JsonException>(() => strategy.ApplyAsync(Guid.NewGuid(), content, CancellationToken.None));
        }
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Apply_GivenRepositoryFailure_RethrowsOriginalException()
    {
        // Arrange
        var integrationEvent = new GameCompletedIntegrationEvent(Guid.NewGuid(), "game-completed",
            Guid.NewGuid(), Guid.NewGuid(), "Quiz", Guid.NewGuid(), 2, 3, DateTime.UtcNow);
        var repository = new Mock<IGameResultRepository>();
        var expected = new InvalidOperationException("Add failed");
        repository.Setup(r => r.AddAsync(It.IsAny<GameResult>())).ThrowsAsync(expected);
        IInboxMessageStrategy strategy = new GameCompletedInboxStrategy(repository.Object);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => strategy.ApplyAsync(
            integrationEvent.EventId, JsonSerializer.Serialize(integrationEvent), CancellationToken.None));

        // Assert
        Assert.Same(expected, actual);
    }
}

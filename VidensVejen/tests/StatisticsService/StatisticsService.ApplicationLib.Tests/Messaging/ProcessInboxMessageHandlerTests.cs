using System.Data;
using Moq;
using StatisticsService.ApplicationLib.Messaging.Inbox.Handlers;
using StatisticsService.ApplicationLib.Messaging.Inbox.Strategies;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;
using VidensVejen.BuildingBlocksLib.UnitOfWork;

namespace StatisticsService.ApplicationLib.Tests.Messaging;

public class ProcessInboxMessageHandlerTests
{
    private static InboxMessage CreateMessage()
    {
        return new InboxMessage { Id = Guid.NewGuid(), Type = "GameCompleted", Topic = "game-completed", Content = "{}" };
    }

    [Fact]
    public async Task Handle_GivenUnprocessedMessage_AppliesStrategyMarksAndCommits()
    {
        // Arrange
        using var cancellation = new CancellationTokenSource();
        var token = cancellation.Token;
        var message = CreateMessage();
        var inbox = new Mock<IInboxRepository>();
        inbox.Setup(r => r.FindAsync(message.Id, token)).ReturnsAsync(message);
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(message.Type);
        strategy.Setup(s => s.ApplyAsync(message.Id, message.Content, token)).Returns(Task.CompletedTask);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        await handler.HandleAsync(message.Id, token);

        // Assert
        strategy.Verify(s => s.ApplyAsync(message.Id, message.Content, token), Times.Once);
        Assert.NotNull(message.ProccessedOnUtc);
        work.Verify(w => w.BeginTransaction(IsolationLevel.Serializable), Times.Once);
        work.Verify(w => w.SaveChangesAsync(), Times.Once);
        work.Verify(w => w.Commit(), Times.Once);
        work.Verify(w => w.Rollback(), Times.Never);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_GivenMissingOrProcessedMessage_SkipsStrategyAndCommits(bool processed)
    {
        // Arrange
        var message = CreateMessage();
        if (processed)
        {
            message.SetProccesedAtUtc();
        }
        var inbox = new Mock<IInboxRepository>();
        inbox.Setup(r => r.FindAsync(message.Id, CancellationToken.None)).ReturnsAsync(processed ? message : null);
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(message.Type);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        await handler.HandleAsync(message.Id, CancellationToken.None);

        // Assert
        strategy.Verify(s => s.ApplyAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        work.Verify(w => w.SaveChangesAsync(), Times.Never);
        work.Verify(w => w.Commit(), Times.Once);
        work.Verify(w => w.Rollback(), Times.Never);
    }

    [Fact]
    public async Task Handle_GivenUnknownType_RollsBackWithoutProcessing()
    {
        // Arrange
        var message = CreateMessage();
        var inbox = new Mock<IInboxRepository>();
        inbox.Setup(r => r.FindAsync(message.Id, CancellationToken.None)).ReturnsAsync(message);
        var work = new Mock<IUnitOfWork>();
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, []);

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(message.Id, CancellationToken.None));

        // Assert
        Assert.Null(message.ProccessedOnUtc);
        work.Verify(w => w.SaveChangesAsync(), Times.Never);
        work.Verify(w => w.Commit(), Times.Never);
        work.Verify(w => w.Rollback(), Times.Once);
    }

    [Fact]
    public async Task Handle_GivenStrategyFailure_RollsBackAndRethrows()
    {
        // Arrange
        var message = CreateMessage();
        var inbox = new Mock<IInboxRepository>();
        inbox.Setup(r => r.FindAsync(message.Id, CancellationToken.None)).ReturnsAsync(message);
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(message.Type);
        var expected = new InvalidOperationException("Strategy failed");
        strategy.Setup(s => s.ApplyAsync(message.Id, message.Content, CancellationToken.None)).ThrowsAsync(expected);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(message.Id, CancellationToken.None));

        // Assert
        Assert.Same(expected, actual);
        work.Verify(w => w.SaveChangesAsync(), Times.Never);
        work.Verify(w => w.Commit(), Times.Never);
        work.Verify(w => w.Rollback(), Times.Once);
    }

    [Fact]
    public async Task Handle_GivenSaveFailure_RollsBackAndRethrows()
    {
        // Arrange
        var message = CreateMessage();
        var inbox = new Mock<IInboxRepository>();
        inbox.Setup(r => r.FindAsync(message.Id, CancellationToken.None)).ReturnsAsync(message);
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(message.Type);
        var expected = new InvalidOperationException("Save failed");
        work.Setup(w => w.SaveChangesAsync()).ThrowsAsync(expected);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(message.Id, CancellationToken.None));

        // Assert
        Assert.Same(expected, actual);
        work.Verify(w => w.SaveChangesAsync(), Times.Once);
        work.Verify(w => w.Commit(), Times.Never);
        work.Verify(w => w.Rollback(), Times.Once);
    }

    [Fact]
    public async Task Handle_GivenSameEventTwice_AppliesStrategyOnlyOnce()
    {
        // Arrange
        var message = CreateMessage();
        var inbox = new Mock<IInboxRepository>();
        inbox.Setup(r => r.FindAsync(message.Id, CancellationToken.None)).ReturnsAsync(message);
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(message.Type);
        strategy.Setup(s => s.ApplyAsync(message.Id, message.Content, CancellationToken.None)).Returns(Task.CompletedTask);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        await handler.HandleAsync(message.Id, CancellationToken.None);
        await handler.HandleAsync(message.Id, CancellationToken.None);

        // Assert
        Assert.NotNull(message.ProccessedOnUtc);
        strategy.Verify(s => s.ApplyAsync(message.Id, message.Content, CancellationToken.None), Times.Once);
        work.Verify(w => w.SaveChangesAsync(), Times.Once);
        work.Verify(w => w.Commit(), Times.Exactly(2));
        work.Verify(w => w.Rollback(), Times.Never);
    }

    [Fact]
    public async Task Handle_GivenLookupFailure_RollsBackWithoutApplyingStrategy()
    {
        // Arrange
        var eventId = Guid.NewGuid();
        var inbox = new Mock<IInboxRepository>();
        var expected = new InvalidOperationException("Lookup failed");
        inbox.Setup(r => r.FindAsync(eventId, CancellationToken.None)).ThrowsAsync(expected);
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns("GameCompleted");
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(eventId, CancellationToken.None));

        // Assert
        Assert.Same(expected, actual);
        strategy.Verify(s => s.ApplyAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        work.Verify(w => w.SaveChangesAsync(), Times.Never);
        work.Verify(w => w.Commit(), Times.Never);
        work.Verify(w => w.Rollback(), Times.Once);
    }

    [Fact]
    public async Task Handle_GivenCommitFailure_RollsBackAndRethrows()
    {
        // Arrange
        var message = CreateMessage();
        var inbox = new Mock<IInboxRepository>();
        inbox.Setup(r => r.FindAsync(message.Id, CancellationToken.None)).ReturnsAsync(message);
        var work = new Mock<IUnitOfWork>();
        var expected = new InvalidOperationException("Commit failed");
        work.Setup(w => w.Commit()).Throws(expected);
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(message.Type);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(message.Id, CancellationToken.None));

        // Assert
        Assert.Same(expected, actual);
        work.Verify(w => w.SaveChangesAsync(), Times.Once);
        work.Verify(w => w.Commit(), Times.Once);
        work.Verify(w => w.Rollback(), Times.Once);
    }
}

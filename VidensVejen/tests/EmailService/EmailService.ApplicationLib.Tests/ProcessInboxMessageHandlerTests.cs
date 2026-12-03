namespace EmailService.ApplicationLib.Tests;

public class ProcessInboxMessageHandlerTests
{
    private const string EventType = "Tests.UserRegistered";

    private static InboxMessage Message()
    {
        return new InboxMessage
        {
            Id = Guid.NewGuid(),
            Type = EventType,
            Topic = "user-registered",
            Content = "{}",
            RecievedOnUtc = DateTime.UtcNow
        };
    }

    [Fact]
    public async Task Handle_GivenPendingMessage_AppliesMatchingStrategyThenSavesAndCommits()
    {
        // Arrange
        var token = TestContext.Current.CancellationToken;
        var message = Message();
        var inbox = new Mock<IInboxRepository>();
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        var other = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(EventType);
        other.SetupGet(s => s.EventType).Returns("Other");
        inbox.Setup(r => r.FindAsync(message.Id, token)).ReturnsAsync(message);
        strategy.Setup(s => s.ApplyAsync(message.Id, message.Content, token)).ReturnsAsync((OutboxMessage?)null);
        work.Setup(w => w.SaveChangesAsync()).Callback(() => Assert.NotNull(message.ProccessedOnUtc)).Returns(Task.CompletedTask);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [other.Object, strategy.Object]);

        // Act
        await handler.HandleAsync(message.Id, token);

        // Assert
        strategy.Verify(s => s.ApplyAsync(message.Id, message.Content, token), Times.Once);
        other.Verify(s => s.ApplyAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        work.Verify(w => w.BeginTransaction(IsolationLevel.Serializable), Times.Once);
        work.Verify(w => w.SaveChangesAsync(), Times.Once);
        work.Verify(w => w.Commit(), Times.Once);
        work.Verify(w => w.Rollback(), Times.Never);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_GivenMissingOrProcessedMessage_DoesNotSendAgain(bool processed)
    {
        // Arrange
        var message = Message();
        message.SetProccesedAtUtc();
        var inbox = new Mock<IInboxRepository>();
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(EventType);
        inbox.Setup(r => r.FindAsync(message.Id, It.IsAny<CancellationToken>())).ReturnsAsync(processed ? message : null);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        await handler.HandleAsync(message.Id, TestContext.Current.CancellationToken);

        // Assert
        strategy.Verify(s => s.ApplyAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        work.Verify(w => w.SaveChangesAsync(), Times.Never);
        work.Verify(w => w.Commit(), Times.Once);
        work.Verify(w => w.Rollback(), Times.Never);
    }

    [Fact]
    public async Task Handle_GivenUnknownEvent_RollsBackWithoutMarkingProcessed()
    {
        // Arrange
        var message = Message();
        var inbox = new Mock<IInboxRepository>();
        var work = new Mock<IUnitOfWork>();
        inbox.Setup(r => r.FindAsync(message.Id, It.IsAny<CancellationToken>())).ReturnsAsync(message);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, []);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(message.Id, TestContext.Current.CancellationToken));
        Assert.Null(message.ProccessedOnUtc);
        work.Verify(w => w.Rollback(), Times.Once);
        work.Verify(w => w.SaveChangesAsync(), Times.Never);
        work.Verify(w => w.Commit(), Times.Never);
    }

    [Theory]
    [InlineData("lookup")]
    [InlineData("send")]
    [InlineData("save")]
    [InlineData("commit")]
    public async Task Handle_GivenFailure_RollsBackAndRethrows(string stage)
    {
        // Arrange
        var message = Message();
        var inbox = new Mock<IInboxRepository>();
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(EventType);
        inbox.Setup(r => r.FindAsync(message.Id, It.IsAny<CancellationToken>())).ReturnsAsync(message);
        strategy.Setup(s => s.ApplyAsync(message.Id, message.Content, It.IsAny<CancellationToken>())).ReturnsAsync((OutboxMessage?)null);
        var expected = new InvalidOperationException(stage);
        if (stage == "lookup")
        {
            inbox.Setup(r => r.FindAsync(message.Id, It.IsAny<CancellationToken>())).ThrowsAsync(expected);
        }
        if (stage == "send")
        {
            strategy.Setup(s => s.ApplyAsync(message.Id, message.Content, It.IsAny<CancellationToken>())).ThrowsAsync(expected);
        }
        if (stage == "save")
        {
            work.Setup(w => w.SaveChangesAsync()).ThrowsAsync(expected);
        }
        if (stage == "commit")
        {
            work.Setup(w => w.Commit()).Throws(expected);
        }
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(message.Id, TestContext.Current.CancellationToken));

        // Assert
        Assert.Same(expected, actual);
        work.Verify(w => w.Rollback(), Times.Once);
        if (stage == "lookup" || stage == "send")
        {
            Assert.Null(message.ProccessedOnUtc);
            work.Verify(w => w.SaveChangesAsync(), Times.Never);
        }
        if (stage != "commit")
        {
            work.Verify(w => w.Commit(), Times.Never);
        }
    }

    [Fact]
    public async Task Handle_GivenSameEventTwice_SendsOnlyOnce()
    {
        // Arrange
        var message = Message();
        var inbox = new Mock<IInboxRepository>();
        inbox.Setup(r => r.FindAsync(message.Id, It.IsAny<CancellationToken>())).ReturnsAsync(message);
        var work = new Mock<IUnitOfWork>();
        var strategy = new Mock<IInboxMessageStrategy>();
        strategy.SetupGet(s => s.EventType).Returns(EventType);
        strategy.Setup(s => s.ApplyAsync(message.Id, message.Content, It.IsAny<CancellationToken>())).ReturnsAsync((OutboxMessage?)null);
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, [strategy.Object]);

        // Act
        await handler.HandleAsync(message.Id, TestContext.Current.CancellationToken);
        await handler.HandleAsync(message.Id, TestContext.Current.CancellationToken);

        // Assert
        strategy.Verify(s => s.ApplyAsync(message.Id, message.Content, It.IsAny<CancellationToken>()), Times.Once);
        work.Verify(w => w.SaveChangesAsync(), Times.Once);
        work.Verify(w => w.Commit(), Times.Exactly(2));
    }
    [Fact]
    public async Task Handle_GivenCancellation_RollsBackWithoutCommitting()
    {
        // Arrange
        var token = TestContext.Current.CancellationToken;
        var inbox = new Mock<IInboxRepository>();
        var work = new Mock<IUnitOfWork>();
        inbox.Setup(r => r.FindAsync(It.IsAny<Guid>(), token)).ThrowsAsync(new OperationCanceledException(token));
        var handler = new ProcessInboxMessageHandler(inbox.Object, work.Object, []);

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => handler.HandleAsync(Guid.NewGuid(), token));
        work.Verify(w => w.Rollback(), Times.Once);
        work.Verify(w => w.Commit(), Times.Never);
        work.Verify(w => w.SaveChangesAsync(), Times.Never);
    }
}

namespace EmailService.ApplicationLib.Tests;

public class SendUserRegisteredEmailStrategyTests
{
    [Fact]
    public void EventType_UsesUserRegisteredIntegrationEvent()
    {
        // Arrange
        IInboxMessageStrategy strategy = new SendUserReqisteredEmailStrategy(
            Mock.Of<IEmailSenderService>(), NullLogger<SendUserReqisteredEmailStrategy>.Instance);

        // Assert
        Assert.Equal(typeof(UserRegisteredIntegrationEvent).FullName, strategy.EventType);
    }

    [Fact]
    public async Task Apply_GivenRegistration_SendsWelcomeEmailWithoutOutboxMessage()
    {
        // Arrange
        var registration = new UserRegisteredIntegrationEvent(Guid.NewGuid(), "user-registered", Guid.NewGuid(),
            "Søren", "Øster", "soren@example.com");
        var sender = new Mock<IEmailSenderService>();
        SendEmailDto? email = null;
        sender.Setup(s => s.SendAsync(It.IsAny<SendEmailDto>())).Callback<SendEmailDto>(value => email = value)
            .Returns(Task.CompletedTask);
        IInboxMessageStrategy strategy = new SendUserReqisteredEmailStrategy(
            sender.Object, NullLogger<SendUserReqisteredEmailStrategy>.Instance);

        // Act
        var outbox = await strategy.ApplyAsync(registration.EventId, JsonSerializer.Serialize(registration),
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Null(outbox);
        Assert.NotNull(email);
        Assert.Equal("Søren Øster", email.Name);
        Assert.Equal(registration.Email, email.Email);
        Assert.Equal("Bekræftelse for bruger oprettelse", email.Subject);
        Assert.Contains("Søren Øster", email.Body);
        Assert.Contains(registration.Email, email.Body);
        Assert.Contains("Velkommen til VidensVejen", email.Body);
        Assert.Contains("{{LogoCid}}", email.Body);
        sender.Verify(s => s.SendAsync(email), Times.Once);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("not-json")]
    public async Task Apply_GivenInvalidJson_ThrowsWithoutSending(string content)
    {
        // Arrange
        var sender = new Mock<IEmailSenderService>();
        IInboxMessageStrategy strategy = new SendUserReqisteredEmailStrategy(
            sender.Object, NullLogger<SendUserReqisteredEmailStrategy>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<JsonException>(() => strategy.ApplyAsync(Guid.NewGuid(), content,
            TestContext.Current.CancellationToken));
        sender.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Apply_GivenNullEvent_ThrowsWithoutSending()
    {
        // Arrange
        var sender = new Mock<IEmailSenderService>();
        IInboxMessageStrategy strategy = new SendUserReqisteredEmailStrategy(
            sender.Object, NullLogger<SendUserReqisteredEmailStrategy>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => strategy.ApplyAsync(Guid.NewGuid(), "null",
            TestContext.Current.CancellationToken));
        sender.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Apply_GivenSendFailure_RethrowsOriginalException()
    {
        // Arrange
        var sender = new Mock<IEmailSenderService>();
        var expected = new InvalidOperationException("SMTP unavailable");
        sender.Setup(s => s.SendAsync(It.IsAny<SendEmailDto>())).ThrowsAsync(expected);
        var registration = new UserRegisteredIntegrationEvent(Guid.NewGuid(), "user-registered", Guid.NewGuid(),
            "Sue", "Storm", "sue@example.com");
        IInboxMessageStrategy strategy = new SendUserReqisteredEmailStrategy(
            sender.Object, NullLogger<SendUserReqisteredEmailStrategy>.Instance);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => strategy.ApplyAsync(
            registration.EventId, JsonSerializer.Serialize(registration), TestContext.Current.CancellationToken));

        // Assert
        Assert.Same(expected, actual);
        sender.Verify(s => s.SendAsync(It.IsAny<SendEmailDto>()), Times.Once);
    }
}

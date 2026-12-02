namespace VidensVejen.Web.Tests.Services;

public class QuizServiceTests
{
    [Fact]
    public async Task GetPublished_UsesAdminEndpoint()
    {
        // Arrange
        Uri? requested = null;
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync",
            ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => requested = request.RequestUri)
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(Array.Empty<QuizResponse>()) });
        using var client = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };
        IQuizService service = new QuizService(client);

        // Act
        var result = await service.GetPublishedAsync();

        // Assert
        Assert.Empty(result);
        Assert.Equal("/quizzes-api/admin", requested!.PathAndQuery);
    }

    [Fact]
    public async Task GetPublished_GivenFailure_Throws()
    {
        // Arrange
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync",
            ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        using var client = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };
        IQuizService service = new QuizService(client);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetPublishedAsync());
    }
}

namespace VidensVejen.Web.Tests.Services;

public class QuizServiceTests
{
    [Fact]
    public async Task GetPublishedForExhibition_GivenId_UsesFilteredEndpoint()
    {
        // Arrange
        var exhibitionId = Guid.NewGuid();
        Uri? requested = null;
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync",
            ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => requested = request.RequestUri)
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(Array.Empty<QuizResponse>()) });
        using var client = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };
        IQuizService service = new VidensVejen.Web.Services.QuizService(client);

        // Act
        var result = await service.GetPublishedForExhibitionAsync(exhibitionId);

        // Assert
        Assert.Empty(result);
        Assert.Equal($"?exhibitionId={exhibitionId:D}", requested!.Query);
        Assert.Equal("/quizzes-api", requested.AbsolutePath);
    }

    [Fact]
    public async Task GetPublishedForExhibition_GivenFailure_Throws()
    {
        // Arrange
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync",
            ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        using var client = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };
        IQuizService service = new VidensVejen.Web.Services.QuizService(client);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetPublishedForExhibitionAsync(Guid.NewGuid()));
    }
}

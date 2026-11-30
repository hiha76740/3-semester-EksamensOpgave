namespace VidensVejen.Web.Tests.Services;

public class ImageServiceTests
{
    [Theory]
    [InlineData("/uploads/image.png", "https://example.test/uploads/image.png")]
    [InlineData("https://images.test/image.png", "https://images.test/image.png")]
    public async Task GetUrl_GivenImageResponse_ReturnsAbsoluteUrl(string returnedUrl, string expected)
    {
        // Arrange
        var id = Guid.NewGuid();
        Uri? requested = null;
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync",
            ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => requested = request.RequestUri)
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new ImageUrlResponse(returnedUrl)) });
        using var client = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };
        IImageService service = new VidensVejen.Web.Services.ImageService(client);

        // Act
        var url = await service.GetUrlAsync(id);

        // Assert
        Assert.Equal(expected, url);
        Assert.Equal($"/images-api/{id:D}", requested!.AbsolutePath);
    }

    [Fact]
    public async Task GetUrl_GivenHttpFailure_Throws()
    {
        // Arrange
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync",
            ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.NotFound));
        using var client = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };
        IImageService service = new VidensVejen.Web.Services.ImageService(client);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetUrlAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetUrl_GivenNullResponse_ThrowsJsonException()
    {
        // Arrange
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync",
            ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("null") });
        using var client = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };
        IImageService service = new VidensVejen.Web.Services.ImageService(client);

        // Act & Assert
        await Assert.ThrowsAsync<JsonException>(() => service.GetUrlAsync(Guid.NewGuid()));
    }
}

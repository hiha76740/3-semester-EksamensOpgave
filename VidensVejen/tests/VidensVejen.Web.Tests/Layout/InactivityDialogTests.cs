using System.Net.Http;

namespace VidensVejen.Web.Tests.Layout;

public class InactivityDialogTests : BunitContext
{
    private readonly Mock<IAuthService> _authentication = new();

    public InactivityDialogTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./js/inactivity.js");
        Services.AddRadzenComponents();
        Services.AddSingleton(_authentication.Object);
    }

    [Fact]
    public async Task Refresh_GivenSuccessfulRequest_ReturnsTrue()
    {
        // Arrange
        _authentication.Setup(s => s.RefreshAsync()).Returns(Task.CompletedTask);
        var cut = Render<InactivityDialog>();

        // Act
        var refreshed = await cut.InvokeAsync(cut.Instance.RefreshSessionAsync);

        // Assert
        Assert.True(refreshed);
        _authentication.Verify(s => s.RefreshAsync(), Times.Once);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Refresh_GivenServiceFailure_ReturnsFalse(bool cancelled)
    {
        // Arrange
        Exception failure = new HttpRequestException("Refresh failed");
        if (cancelled)
        {
            failure = new OperationCanceledException();
        }
        _authentication.Setup(s => s.RefreshAsync()).ThrowsAsync(failure);
        var cut = Render<InactivityDialog>();

        // Act
        var refreshed = await cut.InvokeAsync(cut.Instance.RefreshSessionAsync);

        // Assert
        Assert.False(refreshed);
        _authentication.Verify(s => s.RefreshAsync(), Times.Once);
    }

    [Fact]
    public async Task LogOut_GivenDialogRequest_InvokesParentCallback()
    {
        // Arrange
        var loggedOut = false;
        var cut = Render<InactivityDialog>(parameter => parameter.Add(c => c.LogOut, () => loggedOut = true));

        // Act
        await cut.InvokeAsync(cut.Instance.LogOutAsync);

        // Assert
        Assert.True(loggedOut);
        _authentication.Verify(s => s.RefreshAsync(), Times.Never);
    }
}

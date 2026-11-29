using System.Net;
using System.Net.Http;
using VidensVejen.ContractsLib.Responses.AuthService;
using VidensVejen.Web.Authentication;

namespace VidensVejen.Web.Tests.Layout;

public class MainLayoutTests : BunitContext
{
    private readonly Mock<IAuthService> _authentication = new();

    public MainLayoutTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./js/inactivity.js");
        Services.AddRadzenComponents();
        Services.RemoveAll<IAuthorizationService>();
        Services.RemoveAll<IAuthorizationPolicyProvider>();
        Services.AddBlazorAuthenticationDI();
        var users = new Mock<IAuthUserService>();
        users.Setup(s => s.GetAuthUserAsync()).ReturnsAsync(new AuthUserResponse(Guid.NewGuid(), "user@example.com", [], [1]));
        var provider = new CustomAuthenticationStateProvider(users.Object);
        Services.AddSingleton(provider);
        Services.AddSingleton<AuthenticationStateProvider>(provider);
        Services.AddSingleton(_authentication.Object);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LogOut_GivenSuccessOrUnauthorized_NavigatesToLogin(bool unauthorized)
    {
        // Arrange
        if (unauthorized)
        {
            _authentication.Setup(s => s.LogOut()).ThrowsAsync(new HttpRequestException("Unauthorized", null, HttpStatusCode.Unauthorized));
        }
        else
        {
            _authentication.Setup(s => s.LogOut()).Returns(Task.CompletedTask);
        }
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<MainLayout>());
        cut.WaitForAssertion(() => Assert.Single(cut.FindComponents<InactivityDialog>()));
        var dialog = cut.FindComponent<InactivityDialog>().Instance;

        // Act
        await cut.InvokeAsync(dialog.LogOut.InvokeAsync);

        // Assert
        _authentication.Verify(s => s.LogOut(), Times.Once);
        Assert.EndsWith("login", Services.GetRequiredService<NavigationManager>().Uri);
        Assert.Empty(cut.FindComponents<InactivityDialog>());
    }

    [Fact]
    public async Task LogOut_GivenServerFailure_ShowsErrorAndKeepsUserOnPage()
    {
        // Arrange
        _authentication.Setup(s => s.LogOut()).ThrowsAsync(new HttpRequestException("Server unavailable"));
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<MainLayout>());
        cut.WaitForAssertion(() => Assert.Single(cut.FindComponents<InactivityDialog>()));
        var originalUrl = Services.GetRequiredService<NavigationManager>().Uri;
        var dialog = cut.FindComponent<InactivityDialog>().Instance;

        // Act
        var logout = cut.InvokeAsync(dialog.LogOut.InvokeAsync);
        cut.WaitForAssertion(() => Assert.Contains("Log ud kunne ikke bekræftes", cut.Markup));
        await cut.InvokeAsync(() => Services.GetRequiredService<DialogService>().Close(true));
        await logout;

        // Assert
        Assert.Equal(originalUrl, Services.GetRequiredService<NavigationManager>().Uri);
        Assert.Single(cut.FindComponents<InactivityDialog>());
        _authentication.Verify(s => s.LogOut(), Times.Once);
    }
}

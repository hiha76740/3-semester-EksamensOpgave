namespace VidensVejen.Web.Tests.Images;

public class ImageListComponentTests : BunitContext
{
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

    public ImageListComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        // Replace bUnit's placeholders with the application's real authorization services.
        Services.RemoveAll<IAuthorizationService>();
        Services.RemoveAll<IAuthorizationPolicyProvider>();
        Services.AddBlazorAuthenticationDI();
        var authentication = new Mock<AuthenticationStateProvider>();
        authentication.Setup(a => a.GetAuthenticationStateAsync())
            .Returns(() => Task.FromResult(new AuthenticationState(_currentUser)));
        Services.AddSingleton(authentication.Object);
    }

    [Fact]
    public void Render_GivenReadPermission_ShowsImageWithoutDeleteButton()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Image.Read")], "Test"));
        var image = new ImageResponse(Guid.NewGuid(), "key", ".png", [1], "/test.png");

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<ImageListComponent>(c => c.Add(x => x.Images, [image])));

        // Assert
        cut.WaitForAssertion(() =>
        {
            Assert.Equal("/test.png", cut.Find("img").GetAttribute("src"));
            Assert.DoesNotContain(cut.FindAll("button"), b => b.TextContent.Contains("Slet"));
        });
    }

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void Render_GivenVersionAndBusyState_ControlsDeleteButton(bool hasVersion, bool busy, bool disabled)
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "Image.Delete")], "Test"));
        byte[] version = [];
        if (hasVersion)
        {
            version = [1];
        }
        var image = new ImageResponse(Guid.NewGuid(), "key", ".png", version, "/test.png");

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<ImageListComponent>(c => c
            .Add(x => x.Images, [image]).Add(x => x.IsDeleting, busy)));

        // Assert
        cut.WaitForAssertion(() =>
        {
            var button = cut.FindAll("button").Single(b => b.TextContent.Contains("Slet"));
            Assert.Equal(disabled, button.HasAttribute("disabled"));
        });
    }
}

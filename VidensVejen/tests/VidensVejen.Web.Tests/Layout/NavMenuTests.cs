namespace VidensVejen.Web.Tests.Layout;

public class NavMenuTests : BunitContext
{
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

    public NavMenuTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        Services.RemoveAll<IAuthorizationService>();
        Services.RemoveAll<IAuthorizationPolicyProvider>();
        Services.AddBlazorAuthenticationDI();
        var authentication = new Mock<AuthenticationStateProvider>();
        authentication.Setup(a => a.GetAuthenticationStateAsync())
            .Returns(() => Task.FromResult(new AuthenticationState(_currentUser)));
        Services.AddSingleton(authentication.Object);
    }

    [Theory]
    [InlineData("User.Read", "users")]
    [InlineData("Exhibition.Publish", "exhibitions")]
    [InlineData("Game.Edit", "games")]
    [InlineData("Image.Read", "images")]
    public void Render_GivenPermission_ShowsMatchingNavigationLink(string permission, string path)
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, permission)], "Test"));

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<NavMenu>());

        // Assert
        cut.WaitForAssertion(() =>
        {
            var links = cut.FindAll("nav a").Select(a => a.GetAttribute("href")).ToList();
            Assert.Contains(path, links);
            Assert.Equal(2, links.Count);
        });
    }

    [Fact]
    public void Render_GivenAnonymousUser_ShowsOnlyFrontPage()
    {
        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<NavMenu>());

        // Assert
        cut.WaitForAssertion(() =>
        {
            Assert.Single(cut.FindAll("nav a"));
            Assert.Contains("Forside", cut.Markup);
        });
    }
}

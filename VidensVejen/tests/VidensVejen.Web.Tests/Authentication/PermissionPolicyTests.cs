namespace VidensVejen.Web.Tests.Authentication;

public class PermissionPolicyTests : BunitContext
{
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

    public PermissionPolicyTests()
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

    [Theory]
    [InlineData("Game.Publish", "Games.Editor", true)]
    [InlineData("Game.Read", "Games.Editor", false)]
    [InlineData("Exhibition.Publish", "Exhibitions.Editor", true)]
    [InlineData("Exhibition.Read", "Exhibitions.Editor", false)]
    [InlineData("User.Read", "Users.Profile", true)]
    [InlineData("User.Create", "Users.Profile", false)]
    [InlineData("Image.Read", "Images.Access", true)]
    [InlineData("Image.Read", "Image.Delete", false)]
    public async Task Authorize_GivenPermission_UsesRegisteredPolicy(string permission, string policy, bool allowed)
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, permission)], "Test"));
        var user = (await Services.GetRequiredService<AuthenticationStateProvider>().GetAuthenticationStateAsync()).User;
        var authorization = Services.GetRequiredService<IAuthorizationService>();

        // Act
        var result = await authorization.AuthorizeAsync(user, null, policy);

        // Assert
        Assert.Equal(allowed, result.Succeeded);
    }
}

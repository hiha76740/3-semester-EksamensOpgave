using VidensVejen.ContractsLib.Responses.AuthService;
using VidensVejen.Web.Authentication;

namespace VidensVejen.Web.Tests.Users;

public class UserProfileComponentTests : BunitContext
{
    private readonly Mock<IAuthUserService> _accounts = new();
    private readonly Mock<IUserService> _profiles = new();
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

    public UserProfileComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        Services.RemoveAll<IAuthorizationService>();
        Services.RemoveAll<IAuthorizationPolicyProvider>();
        Services.AddBlazorAuthenticationDI();
        var authentication = new Mock<AuthenticationStateProvider>();
        authentication.Setup(s => s.GetAuthenticationStateAsync()).Returns(() => Task.FromResult(new AuthenticationState(_currentUser)));
        Services.AddSingleton(authentication.Object);
        Services.AddSingleton(_accounts.Object);
        Services.AddSingleton(_profiles.Object);
        Services.AddSingleton(new CustomAuthenticationStateProvider(_accounts.Object));
    }

    [Theory]
    [InlineData("User.Read", false)]
    [InlineData("User.Edit", true)]
    public void Render_GivenOtherUser_ShowsReadOnlyOrEditableProfile(string permission, bool editable)
    {
        // Arrange
        var targetId = Guid.NewGuid();
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()), new Claim(CustomClaimTypes.Permission, permission)], "Test"));
        var account = new AuthUserResponse(targetId, "sue@example.com", [new PermissionResponse(Guid.NewGuid(), "Game.Read")], [1]);
        _accounts.Setup(s => s.GetByIdAsync(targetId)).ReturnsAsync(account);
        _accounts.Setup(s => s.GetPermissionsAsync()).ReturnsAsync(account.Permissions);
        _profiles.Setup(s => s.GetByIdAsync(targetId)).ReturnsAsync(new UserResponse(targetId, "Sue", "Storm", account.Email, [1]));

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<UserProfileComponent>(component => component.Add(c => c.UserId, targetId)));

        // Assert
        cut.WaitForAssertion(() =>
        {
            Assert.Contains("Game.Read", cut.Markup);
            Assert.Equal(editable, cut.FindComponents<UserProfileFormComponent>().Count == 1);
            Assert.Equal(editable, cut.FindAll("button").Any(b => b.TextContent.Contains("Gem rettigheder")));
        });
        if (!editable)
        {
            _accounts.Verify(s => s.GetPermissionsAsync(), Times.Never);
        }
    }

    [Fact]
    public void Render_GivenOwnProfile_DoesNotShowPermissions()
    {
        // Arrange
        var id = Guid.NewGuid();
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, id.ToString()), new Claim(CustomClaimTypes.Permission, "User.Edit")], "Test"));
        _accounts.Setup(s => s.GetAuthUserAsync()).ReturnsAsync(new AuthUserResponse(id, "sue@example.com", [new PermissionResponse(Guid.NewGuid(), "Game.Read")], [1]));
        _profiles.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(new UserResponse(id, "Sue", "Storm", "sue@example.com", [1]));

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<UserProfileComponent>());

        // Assert
        cut.WaitForAssertion(() =>
        {
            Assert.Single(cut.FindComponents<UserProfileFormComponent>());
            Assert.DoesNotContain("Game.Read", cut.Markup);
            Assert.DoesNotContain("Gem rettigheder", cut.Markup);
        });
        _accounts.Verify(s => s.GetPermissionsAsync(), Times.Never);
    }
}

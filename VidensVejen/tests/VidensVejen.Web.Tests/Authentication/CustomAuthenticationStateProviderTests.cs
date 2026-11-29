using System.Net;
using System.Net.Http;
using VidensVejen.ContractsLib.Responses.AuthService;
using VidensVejen.Web.Authentication;

namespace VidensVejen.Web.Tests.Authentication;

public class CustomAuthenticationStateProviderTests
{
    [Fact]
    public async Task GetState_GivenAccount_CreatesIdentityAndPermissionClaims()
    {
        // Arrange
        var id = Guid.NewGuid();
        var account = new AuthUserResponse(id, "user@example.com",
            [new PermissionResponse(Guid.NewGuid(), "User.Read"), new PermissionResponse(Guid.NewGuid(), "Game.Publish")], [1]);
        var users = new Mock<IAuthUserService>();
        users.Setup(s => s.GetAuthUserAsync()).ReturnsAsync(account);
        var provider = new CustomAuthenticationStateProvider(users.Object);

        // Act
        var state = await provider.GetAuthenticationStateAsync();

        // Assert
        Assert.True(state.User.Identity!.IsAuthenticated);
        Assert.Equal(id.ToString(), state.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        Assert.Equal(account.Email, state.User.Identity.Name);
        Assert.True(state.User.HasClaim(CustomClaimTypes.Permission, "User.Read"));
        Assert.True(state.User.HasClaim(CustomClaimTypes.Permission, "Game.Publish"));
    }

    [Fact]
    public async Task GetState_GivenUnauthorized_ReturnsAnonymousUser()
    {
        // Arrange
        var users = new Mock<IAuthUserService>();
        users.Setup(s => s.GetAuthUserAsync()).ThrowsAsync(new HttpRequestException("Unauthorized", null, HttpStatusCode.Unauthorized));
        var provider = new CustomAuthenticationStateProvider(users.Object);

        // Act
        var state = await provider.GetAuthenticationStateAsync();

        // Assert
        Assert.False(state.User.Identity!.IsAuthenticated);
        Assert.Empty(state.User.Claims);
    }

    [Fact]
    public async Task Refresh_GivenUpdatedAccount_NotifiesSubscribersWithNewClaims()
    {
        // Arrange
        var id = Guid.NewGuid();
        var users = new Mock<IAuthUserService>();
        users.SetupSequence(s => s.GetAuthUserAsync())
            .ReturnsAsync(new AuthUserResponse(id, "old@example.com", [], [1]))
            .ReturnsAsync(new AuthUserResponse(id, "new@example.com", [new PermissionResponse(Guid.NewGuid(), "Game.Publish")], [2]));
        var provider = new CustomAuthenticationStateProvider(users.Object);
        await provider.GetAuthenticationStateAsync();
        Task<AuthenticationState>? notification = null;
        provider.AuthenticationStateChanged += state => notification = state;

        // Act
        await provider.RefreshAuthenticationState();

        // Assert
        Assert.NotNull(notification);
        var updated = await notification;
        Assert.Equal("new@example.com", updated.User.Identity!.Name);
        Assert.True(updated.User.HasClaim(CustomClaimTypes.Permission, "Game.Publish"));
        users.Verify(s => s.GetAuthUserAsync(), Times.Exactly(2));
    }

    [Fact]
    public async Task GetState_GivenServerFailure_DoesNotTreatItAsUnauthorized()
    {
        // Arrange
        var users = new Mock<IAuthUserService>();
        var expected = new HttpRequestException("Server error", null, HttpStatusCode.InternalServerError);
        users.Setup(s => s.GetAuthUserAsync()).ThrowsAsync(expected);
        var provider = new CustomAuthenticationStateProvider(users.Object);

        // Act
        var actual = await Assert.ThrowsAsync<HttpRequestException>(provider.GetAuthenticationStateAsync);

        // Assert
        Assert.Same(expected, actual);
    }
}

using VidensVejen.ContractsLib;

namespace VidensVejen.Web.Tests.Users;

public class UserListComponentTests : BunitContext
{
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

    public UserListComponentTests()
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
    [InlineData("User.Read", "Se profil")]
    [InlineData("User.Edit", "Ændre")]
    [InlineData("User.Delete", "Slet")]
    public void Render_GivenPermission_ShowsOnlyCorrespondingAction(string permission, string expected)
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, permission), new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())], "Test"));
        var user = new UserResponse(Guid.NewGuid(), "Sue", "Storm", "sue@example.com", [1]);

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<UserListComponent>(c => c.Add(x => x.Users, [user])));

        // Assert
        cut.WaitForAssertion(() =>
        {
            var buttons = cut.FindAll("button").Where(b => b.TextContent.Contains("Se profil") || b.TextContent.Contains("Ændre") || b.TextContent.Contains("Slet")).ToList();
            Assert.Single(buttons);
            Assert.Contains(expected, buttons[0].TextContent);
        });
    }

    [Fact]
    public void Render_WithDeletePermission_OnlyAllowsDeletingOtherNonAdminUsers()
    {
        // Arrange
        var currentUserId = Guid.NewGuid();
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(CustomClaimTypes.Permission, "User.Delete"),
                new Claim(ClaimTypes.NameIdentifier, currentUserId.ToString())
            ], "Test"));
        var users = new UserResponse[]
        {
            new(currentUserId, "Egen", "Bruger", "own@example.com", [1]),
            new(BootstrapAdmin.Id, "Admin", "Bruger", "admin@example.com", [1]),
            new(Guid.NewGuid(), "Anden", "Bruger", "other@example.com", [1])
        };

        // Act
        var cut = Render<CascadingAuthenticationState>(parameters => parameters
            .AddChildContent<UserListComponent>(component => component.Add(x => x.Users, users)));

        // Assert
        cut.WaitForAssertion(() =>
        {
            var rows = cut.FindAll("tbody tr");
            Assert.Equal(3, rows.Count);
            var deletableRow = Assert.Single(rows, row => row.QuerySelector("button") != null);
            Assert.Contains("other@example.com", deletableRow.TextContent);
            Assert.Contains("Slet", deletableRow.TextContent);
        });
    }

    [Fact]
    public void Render_GivenReadAndEdit_ShowsEditWithoutDuplicateProfileAction()
    {
        // Arrange
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(CustomClaimTypes.Permission, "User.Read"), new Claim(CustomClaimTypes.Permission, "User.Edit")], "Test"));
        var user = new UserResponse(Guid.NewGuid(), "Sue", "Storm", "sue@example.com", [1]);

        // Act
        var cut = Render<CascadingAuthenticationState>(parameter => parameter.AddChildContent<UserListComponent>(c => c.Add(x => x.Users, [user])));

        // Assert
        cut.WaitForAssertion(() =>
        {
            Assert.Contains("Ændre", cut.Markup);
            Assert.DoesNotContain("Se profil", cut.Markup);
            Assert.DoesNotContain("Slet", cut.Markup);
        });
    }

    [Fact]
    public void ShowsCorrectUser()
    {
        // Arrange
        var user = new UserResponse(
            Guid.NewGuid(),
            "Henrik",
            "Hansen",
            "henrik@example.com",
            [1, 2, 3]);

        // Act
        var cut = Render<CascadingAuthenticationState>(
            parameter => parameter.AddChildContent<UserListComponent>(
                component => component.Add(c => c.Users, [user])));

        // Assert
        cut.WaitForAssertion(() =>
        {
            var cells = cut.FindAll("tbody tr td");
            Assert.Equal("Henrik", cells[0].TextContent.Trim());
            Assert.Equal("Hansen", cells[1].TextContent.Trim());
            Assert.Equal("henrik@example.com", cells[2].TextContent.Trim());
        });
    }

    [Fact]
    public void ListShowsCorrectAmount()
    {
        // Arrange
        var users = new List<UserResponse>
        {
            new(Guid.NewGuid(), "Henrik", "Hansen", "henrik@example.com", [1]),
            new(Guid.NewGuid(), "Lasse", "Sørensen", "lasse@example.com", [1]),
            new(Guid.NewGuid(), "Peter", "Poulsen", "peter@example.com", [1])
        };

        // Act
        var cut = Render<CascadingAuthenticationState>(
            parameter => parameter.AddChildContent<UserListComponent>(
                component => component.Add(c => c.Users, users)));

        // Assert
        cut.WaitForAssertion(() =>
        {
            var rows = cut.FindAll("tbody tr");
            Assert.Equal(3, rows.Count);
        });
    }
}

using VidensVejen.ContractsLib.Requests.AuthService;

namespace VidensVejen.Web.Tests.Users;

public class RegisterUserDialogComponentTests : BunitContext
{
    private readonly Mock<IAuthUserService> _accounts = new();
    private ClaimsPrincipal _user = new(new ClaimsIdentity());

    public RegisterUserDialogComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
        Services.RemoveAll<IAuthorizationService>();
        Services.RemoveAll<IAuthorizationPolicyProvider>();
        Services.AddBlazorAuthenticationDI();
        var authentication = new Mock<AuthenticationStateProvider>();
        authentication.Setup(s => s.GetAuthenticationStateAsync()).Returns(() => Task.FromResult(new AuthenticationState(_user)));
        Services.AddSingleton(authentication.Object);
        Services.AddSingleton(_accounts.Object);
        _accounts.Setup(s => s.GetPermissionsAsync()).ReturnsAsync([]);
    }

    [Fact]
    public void Render_GivenNoPermission_DeniesAccessWithoutFetchingPermissions()
    {
        // Act
        var cut = Render<CascadingAuthenticationState>(p => p.AddChildContent<RegisterUserDialogComponent>());

        // Assert
        Assert.Contains("Du har ikke rettighed", cut.Markup);
        _accounts.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_GivenValidInput_TrimsFieldsDeduplicatesPermissionsAndClearsPassword()
    {
        // Arrange
        _user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(CustomClaimTypes.Permission, "User.Create")], "Test"));
        _accounts.Setup(s => s.RegisterAsync(It.IsAny<RegisterUserRequest>())).ReturnsAsync(HttpStatusCode.Created);
        var permissionId = Guid.NewGuid();
        var cut = Render<CascadingAuthenticationState>(p => p.AddChildContent<RegisterUserDialogComponent>());
        var form = cut.FindComponent<CreateUserFormComponent>().Instance;
        form.Model.Firstname = " Sue ";
        form.Model.Surname = " Storm ";
        form.Model.Email = " sue@example.com ";
        form.Model.Password = "Secret123!";
        form.Model.PermissionIds = [permissionId, permissionId];
        _ = Services.GetRequiredService<DialogService>().OpenAsync<RegisterUserDialogComponent>("Test");
        object? closed = null;
        Services.GetRequiredService<DialogService>().OnClose += value => closed = value;

        // Act
        await cut.InvokeAsync(() => form.SubmitCallback.InvokeAsync(form.Model));

        // Assert
        _accounts.Verify(s => s.RegisterAsync(It.Is<RegisterUserRequest>(r =>
            r.Firstname == "Sue" && r.Surname == "Storm" && r.Email == "sue@example.com" &&
            r.PermissionsIds.Count == 1 && r.Password == "Secret123!")), Times.Once);
        Assert.True(Assert.IsType<bool>(closed));
        Assert.Equal(string.Empty, form.Model.Password);
    }

    [Fact]
    public void Load_GivenFailure_ShowsRetry()
    {
        // Arrange
        _user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(CustomClaimTypes.Permission, "User.Create")], "Test"));
        _accounts.Setup(s => s.GetPermissionsAsync()).ThrowsAsync(new HttpRequestException("Unavailable"));

        // Act
        var cut = Render<CascadingAuthenticationState>(p => p.AddChildContent<RegisterUserDialogComponent>());

        // Assert
        Assert.Contains("Rettighederne kunne ikke hentes", cut.Markup);
        Assert.Contains("Hent rettigheder", cut.Markup);
    }
}

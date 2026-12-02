using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using VidensVejen.ContractsLib.Authentication;
using VidensVejen.Web.ServicesInterfaces;

namespace VidensVejen.Web.Authentication;

/// <summary>
/// Builds and refreshes the authentication state from the signed-in account.
/// </summary>
/// <param name="authUserService">
/// The auth user service used by the operation.
/// </param>
public class CustomAuthenticationStateProvider(IAuthUserService authUserService) : AuthenticationStateProvider
{
    /// <summary>
    /// Builds the current Blazor authentication state from the session account.
    /// </summary>
    /// <returns>
    /// The resulting authentication state.
    /// </returns>
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var authUser = await authUserService.GetAuthUserAsync();

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, authUser.Id.ToString()),
                new(ClaimTypes.Name, authUser.Email)
            };

            foreach (var permission in authUser.Permissions)
            {
                claims.Add(new Claim(CustomClaimTypes.Permission, permission.Name));
            }

            var identity = new ClaimsIdentity(claims, "ApiAuthentication");
            var user = new ClaimsPrincipal(identity);

            return new AuthenticationState(user);
        }
        catch (HttpRequestException ex)
        when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            var anonymousUser = new ClaimsPrincipal(new ClaimsIdentity());

            return new AuthenticationState(anonymousUser);
        }
    }


    /// <summary>
    /// Reloads the authenticated account and notifies authentication state subscribers.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    public async Task RefreshAuthenticationState()
    {
        var state = await GetAuthenticationStateAsync();

        NotifyAuthenticationStateChanged(Task.FromResult(state));
    }
}

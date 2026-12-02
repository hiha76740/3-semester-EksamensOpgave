using System.Security.Claims;
using AuthService.DomainLib.Entities;

namespace AuthService.ApplicationLib.Authentication;

/// <summary>
/// Defines operations for issuing and reading access tokens.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Issues an access token for the supplied account and permissions.
    /// </summary>
    /// <param name="authUser">
    /// The auth user used by the operation.
    /// </param>
    /// <returns>
    /// The result of the operation.
    /// </returns>
    string CreateToken(AuthUser authUser);
    /// <summary>
    /// Reads the principal from an access token during session renewal.
    /// </summary>
    /// <param name="expiredAccessToken">
    /// The expired access token used by the operation.
    /// </param>
    /// <returns>
    /// The resulting claims principal.
    /// </returns>
    ClaimsPrincipal GetPrincipalFromExpiredToken(string expiredAccessToken);
}

using AuthService.FacadeLib.Commands.DTOs;

namespace AuthService.Api.Services;

/// <summary>
/// Defines operations for setting and removing authentication cookies.
/// </summary>
public interface ICookieService
{
    /// <summary>
    /// Writes authentication token values to response cookies.
    /// </summary>
    /// <param name="token">
    /// The token used by the operation.
    /// </param>
    /// <param name="context">
    /// The context used by the operation.
    /// </param>
    void SetTokenInsideCookie(TokenDto token, HttpContext context);
}

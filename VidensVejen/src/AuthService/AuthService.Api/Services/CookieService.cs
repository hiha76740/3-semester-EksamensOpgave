using AuthService.FacadeLib.Commands.DTOs;

namespace AuthService.Api.Services;

/// <summary>
/// Provides setting and removing authentication cookies.
/// </summary>
public class CookieService : ICookieService
{
    void ICookieService.SetTokenInsideCookie(TokenDto token, HttpContext context)
    {
        context.Response.Cookies.Append("accessToken", token.AccessToken,
           new CookieOptions
           {
               Expires = DateTimeOffset.UtcNow.AddHours(8),
               HttpOnly = true,
               IsEssential = true,
               Secure = true,
               SameSite = SameSiteMode.None
           });

        context.Response.Cookies.Append("refreshToken", token.RefreshToken,
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddHours(8),
                HttpOnly = true,
                IsEssential = true,
                Secure = true,
                SameSite = SameSiteMode.None
            });
    }
}

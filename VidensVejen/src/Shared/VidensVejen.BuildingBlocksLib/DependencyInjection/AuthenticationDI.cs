using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using VidensVejen.ContractsLib.Authentication;

namespace VidensVejen.BuildingBlocksLib.DependencyInjection;

/// <summary>
/// Provides extension methods to configure authentication for VidensVejen.
/// </summary>
public static class AuthenticationDI
{
    /// <summary>
    /// Adds VidensVejen JWT bearer authentication to the service collection.
    /// </summary>
    /// <param name="services">
    /// The service collection to configure.
    /// </param>
    /// <param name="builder">
    /// The web application builder used to read JWT configuration.
    /// </param>
    /// <returns>
    /// The configured service collection.
    /// </returns>
    /// <remarks>
    /// Configures issuer, audience, lifetime, and signing key validation. The access token may be
    /// supplied through the accessToken cookie.
    /// </remarks>
    public static IServiceCollection AddVidensVejenAuthentication(this IServiceCollection services, WebApplicationBuilder builder)
    {
        _ = services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                _ = ctx.Request.Cookies.TryGetValue("accessToken", out var accessToken);
                if (string.IsNullOrEmpty(accessToken) == false)
                    ctx.Token = accessToken;

                return Task.CompletedTask;
            }
        };
    });

        return services;
    }

    /// <summary>
    /// Adds VidensVejen authorization policies for application permissions.
    /// </summary>
    /// <param name="services">
    /// The service collection to which the authorization policies are added.
    /// </param>
    /// <returns>
    /// The service collection for method chaining.
    /// </returns>
    public static IServiceCollection AddVidensVejenAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            string[] permissions =
            [
                "User.Create", "User.Edit", "User.Delete", "User.Read",
                "Exhibition.Publish", "Exhibition.Edit", "Exhibition.Delete", "Exhibition.Read",
                "Game.Publish", "Game.Edit", "Game.Delete", "Game.Read",
                "Image.Read", "Image.Delete"
            ];

            foreach (var permission in permissions)
            {
                options.AddPolicy(permission, policy =>
                {
                    policy.RequireAuthenticatedUser()
                    .RequireClaim(CustomClaimTypes.Permission, permission, permission);
                });
            }

            options.AddPolicy("Images.Access", policy => policy.RequireAuthenticatedUser()
                .RequireClaim(CustomClaimTypes.Permission, "Image.Read", "Image.Delete"));
            options.AddPolicy("Users.Access", policy => policy.RequireAuthenticatedUser()
                .RequireClaim(CustomClaimTypes.Permission, "User.Read", "User.Create", "User.Edit", "User.Delete"));
            options.AddPolicy("Users.Profile", policy => policy.RequireAuthenticatedUser()
                .RequireClaim(CustomClaimTypes.Permission, "User.Read", "User.Edit"));
            options.AddPolicy("Users.AccountLookup", policy => policy.RequireAuthenticatedUser()
                .RequireClaim(CustomClaimTypes.Permission, "User.Read", "User.Edit", "User.Delete"));
            options.AddPolicy("Users.List", policy => policy.RequireAuthenticatedUser()
                .RequireClaim(CustomClaimTypes.Permission, "User.Read", "User.Edit", "User.Delete"));
            options.AddPolicy("Exhibitions.Access", policy => policy.RequireAuthenticatedUser()
                .RequireClaim(CustomClaimTypes.Permission, "Exhibition.Read", "Exhibition.Edit", "Exhibition.Publish", "Exhibition.Delete"));
            options.AddPolicy("Exhibitions.Editor", policy => policy.RequireAuthenticatedUser()
                .RequireClaim(CustomClaimTypes.Permission, "Exhibition.Edit", "Exhibition.Publish"));
            options.AddPolicy("Games.Access", policy => policy.RequireAuthenticatedUser()
                .RequireClaim(CustomClaimTypes.Permission, "Game.Read", "Game.Edit", "Game.Publish", "Game.Delete"));
            options.AddPolicy("Games.Editor", policy => policy.RequireAuthenticatedUser()
                .RequireClaim(CustomClaimTypes.Permission, "Game.Edit", "Game.Publish"));
        });

        return services;
    }
}

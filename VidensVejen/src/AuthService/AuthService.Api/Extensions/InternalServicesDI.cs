using AuthService.Api.Services;

namespace AuthService.Api.Extensions;

/// <summary>
/// Provides extension methods to configure internal services for AuthService.
/// </summary>
internal static class InternalServicesDI
{
    /// <summary>
    /// Registers internal services for AuthService in the dependency injection container.
    /// </summary>
    internal static IServiceCollection AddInternalServicesDI(this IServiceCollection services)
    {
        services.AddScoped<ICookieService, CookieService>();

        return services;
    }
}

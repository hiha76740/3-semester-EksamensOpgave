using VidensVejen.Web.Services;
using VidensVejen.Web.ServicesInterfaces;

namespace VidensVejen.Web.Extensions;

/// <summary>
/// Provides extension methods to configure service for VidensVejen.
/// </summary>
public static class ServiceDI
{
    /// <summary>
    /// Registers application services for VidensVejen in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddServiceDI(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuthUserService, AuthUserService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IExhibitionService, ExhibitionService>();
        services.AddScoped<IExhibitionDraftService, ExhibitionDraftService>();
        services.AddScoped<IQuizService, QuizService>();
        services.AddScoped<IImageService, ImageService>();

        return services;
    }
}

using VidensVejen.Web.Services;
using VidensVejen.Web.ServicesInterfaces;

namespace VidensVejen.Web.Extensions;

/// <summary>
/// 
/// </summary>
public static class ServiceDI
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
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

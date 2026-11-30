using VidensVejen.Kiosk.Web.Services;
using VidensVejen.Kiosk.Web.ServicesInterfaces;

namespace VidensVejen.Kiosk.Web.Extensions;

internal static class ServiceDI
{
    internal static IServiceCollection AddServiceDI(this IServiceCollection services)
    {
        services.AddScoped<IExhibitionService, ExhibitionService>();
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        services.AddScoped<IImageService, ImageService>();
        return services;
    }
}

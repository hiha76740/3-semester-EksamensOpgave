using ImageService.ApplicationLib.Handlers;
using ImageService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ImageService.ApplicationLib.Extensions;

/// <summary>
/// Provides extension methods to configure handler for ImageService.
/// </summary>
public static class HandlerDI
{
    /// <summary>
    /// Registers application handlers for ImageService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddHandlerDI(this IServiceCollection services)
    {
        services.AddScoped<IUploadImageHandler, UploadImageHandler>();
        services.AddScoped<IDeleteImageHandler, DeleteImageHandler>();

        return services;
    }
}

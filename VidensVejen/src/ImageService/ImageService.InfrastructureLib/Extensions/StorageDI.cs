using ImageService.ApplicationLib.Storages;
using ImageService.InfrastructureLib.Storages;
using Microsoft.Extensions.DependencyInjection;

namespace ImageService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure storage for ImageService.
/// </summary>
public static class StorageDI
{
    /// <summary>
    /// Registers file storage for ImageService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <param name="imageDirectory">
    /// The image directory used by the operation.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddStorageDI(this IServiceCollection services, string imageDirectory)
    {
        services.AddScoped<IImageStorage>(serviceProvider => new LocalImageStorage(imageDirectory));

        return services;
    }
}

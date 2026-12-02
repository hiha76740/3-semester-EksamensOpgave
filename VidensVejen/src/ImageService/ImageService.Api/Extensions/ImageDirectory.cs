using Microsoft.Extensions.FileProviders;

namespace ImageService.Api.Extensions;

/// <summary>
/// Provides the directory used to store and serve exhibition images.
/// </summary>
public static class ImageDirectory
{
    /// <summary>
    /// Sets the directory used to store exhibition theme images.
    /// </summary>
    /// <param name="builder">
    /// The builder used by the operation.
    /// </param>
    /// <returns>
    /// The result of the operation.
    /// </returns>
    public static string SetThemeImageDirectory(this WebApplicationBuilder builder)
    {
        var imageDirectory = Path.Combine(builder.Environment.ContentRootPath, "Storage", "images", "themes");

        return imageDirectory;
    }

    /// <summary>
    /// Configures the application to serve stored image files.
    /// </summary>
    /// <param name="app">
    /// The app used by the operation.
    /// </param>
    /// <param name="imageDirectory">
    /// The image directory used by the operation.
    /// </param>
    /// <returns>
    /// The supplied application so additional configuration can be chained.
    /// </returns>
    public static WebApplication AddStaticImageFiles(this WebApplication app, string imageDirectory)
    {
        Directory.CreateDirectory(imageDirectory);
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(imageDirectory),
            RequestPath = "/images/themes"
        });

        return app;
    }
}

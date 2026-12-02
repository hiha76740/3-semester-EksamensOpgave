using Microsoft.AspNetCore.Builder;
using Scalar.AspNetCore;

namespace VidensVejen.BuildingBlocksLib.DependencyInjection;

/// <summary>
/// Provides extension methods to configure scalar for VidensVejen.
/// </summary>
public static class ScalarDI
{
    /// <summary>
    /// Configures the Scalar API reference for the service.
    /// </summary>
    /// <param name="app">
    /// The app used by the operation.
    /// </param>
    /// <param name="serviceName">
    /// The service name used by the operation.
    /// </param>
    /// <returns>
    /// The supplied application so additional configuration can be chained.
    /// </returns>
    public static WebApplication AddCustomScalar(this WebApplication app, string serviceName)
    {
        app.MapScalarApiReference(options =>
        {
            options.Title = $"{serviceName} Api";
            ;
            options.HiddenClients = true;
            options.DocumentDownloadType = DocumentDownloadType.None;
        });

        return app;
    }
}

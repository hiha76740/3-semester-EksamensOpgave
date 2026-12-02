using Microsoft.AspNetCore.OpenApi;

namespace VidensVejen.BuildingBlocksLib.DependencyInjection;

/// <summary>
/// Provides extension methods to configure open api for VidensVejen.
/// </summary>
public static class OpenApiDI
{
    /// <summary>
    /// Configures the service title and description in its OpenAPI document.
    /// </summary>
    /// <param name="options">
    /// The options used by the operation.
    /// </param>
    /// <param name="serviceName">
    /// The service name used by the operation.
    /// </param>
    public static void WithCustomApiInfo(this OpenApiOptions options, string serviceName)
    {
        options.AddDocumentTransformer((document, context, cancellationToken) =>
        {
            document.Info.Title = $"{serviceName} Api | v1";
            document.Info.Description = $"{serviceName} Api for Videns Vejen";

            return Task.CompletedTask;
        });
    }
}

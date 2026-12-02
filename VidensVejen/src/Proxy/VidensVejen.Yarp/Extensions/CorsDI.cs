namespace VidensVejen.Yarp.Extensions;

/// <summary>
/// Provides extension methods to configure cors for VidensVejen.
/// </summary>
public static class CorsDI
{
    /// <summary>
    /// Registers the cross-origin policy for the configured frontend origins.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <param name="policyName">
    /// The policy name used by the operation.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddVidensVejenCors(this IServiceCollection services, string policyName)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(policyName, policy =>
            {
                policy.WithOrigins(
                    "https://localhost:7237",
                    "https://localhost:7296",
                    "http://localhost:5001",
                    "http://localhost:5091")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
            });
        });

        return services;
    }
}

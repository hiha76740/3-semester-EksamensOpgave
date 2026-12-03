using EmailService.ApplicationLib.Services;
using EmailService.InfrastructureLib.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EmailService.InfrastructureLib.Extensions;

/// <summary>
/// Provides dependency injection registration extensions for email sender services.
/// </summary>
public static class ServiceDI
{
    /// <summary>
    /// Registers email sender services with the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection to which the email sender service is added.</param>
    /// <returns>The service collection with email sender services registered.</returns>
    public static IServiceCollection AddServiceDI(this IServiceCollection services)
    {
        services.AddScoped<IEmailSenderService, MailKitEmailSender>();

        return services;
    }
}

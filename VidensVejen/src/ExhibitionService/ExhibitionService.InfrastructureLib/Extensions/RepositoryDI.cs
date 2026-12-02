using ExhibitionService.ApplicationLib.Repositories;
using ExhibitionService.InfrastructureLib.Repositories;
using Microsoft.Extensions.DependencyInjection;
using VidensVejen.BuildingBlocksLib.Messaging.Outbox;

namespace ExhibitionService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure repository for ExhibitionService.
/// </summary>
public static class RepositoryDI
{
    /// <summary>
    /// Registers repositories for ExhibitionService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddRepositoryDI(this IServiceCollection services)
    {
        services.AddScoped<IExhibitionRepository, ExhibitionRepository>();
        services.AddScoped<IExhibitionDraftRepository, ExhibitionDraftRepository>();
        services.AddScoped<IOutboxRepository, OutboxRepository>();

        return services;
    }
}

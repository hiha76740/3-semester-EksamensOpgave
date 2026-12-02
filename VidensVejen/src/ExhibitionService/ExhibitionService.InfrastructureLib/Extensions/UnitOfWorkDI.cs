using ExhibitionService.InfrastructureLib.UnitOfWorks;
using Microsoft.Extensions.DependencyInjection;
using VidensVejen.BuildingBlocksLib.UnitOfWork;

namespace ExhibitionService.InfrastructureLib.Extensions;

/// <summary>
/// Provides extension methods to configure unit of work for ExhibitionService.
/// </summary>
public static class UnitOfWorkDI
{
    /// <summary>
    /// Registers the unit of work for ExhibitionService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddUnitOfWorkDI(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, EFUnitOfWork>();

        return services;
    }
}

using ExhibitionService.ApplicationLib.Handlers;
using ExhibitionService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ExhibitionService.ApplicationLib.Extensions;

/// <summary>
/// Provides extension methods to configure handler for ExhibitionService.
/// </summary>
public static class HandlerDI
{
    /// <summary>
    /// Registers application handlers for ExhibitionService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddHandlerDI(this IServiceCollection services)
    {
        services.AddScoped<ICreateExhibitionDraftHandler, CreateExhibitionDraftHandler>();
        services.AddScoped<IPublishExhibitionHandler, PublishExhibitionHandler>();
        services.AddScoped<IUpdateExhibitionDraftHandler, UpdateExhibitionDraftHandler>();
        services.AddScoped<IDeleteExhibitionHandler, DeleteExhibitionHandler>();
        services.AddScoped<IDeleteExhibitionDraftHandler, DeleteExhibitionDraftHandler>();

        return services;
    }
}

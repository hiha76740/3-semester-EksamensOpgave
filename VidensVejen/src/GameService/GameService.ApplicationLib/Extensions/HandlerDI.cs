using GameService.ApplicationLib.Handlers;
using GameService.ApplicationLib.Messaging.Outbox;
using GameService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GameService.ApplicationLib.Extensions;

/// <summary>
/// Provides extension methods to configure handler for GameService.
/// </summary>
public static class HandlerDI
{
    /// <summary>
    /// Registers application handlers for GameService in the dependency injection container.
    /// </summary>
    /// <param name="services">
    /// The service collection to register dependencies in.
    /// </param>
    /// <returns>
    /// The supplied service collection so additional configuration can be chained.
    /// </returns>
    public static IServiceCollection AddHandlerDI(this IServiceCollection services)
    {
        services.AddScoped<ICreateQuizDraftHandler, CreateQuizDraftHandler>();
        services.AddScoped<IUpdateQuizDraftHandler, UpdateQuizDraftHandler>();
        services.AddScoped<IPublishQuizHandler, PublishQuizHandler>();
        services.AddScoped<IStartSessionHandler, StartSessionHandler>();
        services.AddScoped<IAnswerQuestionHandler, AnswerQuestionHandler>();
        services.AddScoped<IFinishSessionHandler, FinishSessionHandler>();
        services.AddScoped<IDeleteQuizHandler, DeleteQuizHandler>();
        services.AddScoped<IDeleteDraftHandler, DeleteQuizDraftHandler>();
        services.AddScoped<PublishOutboxMessageHandler>();

        return services;
    }
}

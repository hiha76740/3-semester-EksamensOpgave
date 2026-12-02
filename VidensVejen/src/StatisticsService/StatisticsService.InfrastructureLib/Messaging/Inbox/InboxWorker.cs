using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StatisticsService.ApplicationLib.Messaging.Inbox.Handlers;
using VidensVejen.BuildingBlocksLib.Messaging.Inbox;

namespace StatisticsService.InfrastructureLib.Messaging.Inbox;

/// <summary>
/// Processes pending inbox messages in the background.
/// </summary>
/// <param name="scopeFactory">
/// The factory used to create a dependency injection scope for background work.
/// </param>
/// <param name="logger">
/// The logger used to record activity and failures.
/// </param>
public class InboxWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<InboxWorker> logger) : BackgroundService
{
    /// <summary>
    /// Runs the background processing loop until cancellation is requested.
    /// </summary>
    /// <param name="stoppingToken">
    /// The token signaled when the background service is stopping.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            IReadOnlyList<Guid> eventIds;

            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var repository = scope.ServiceProvider.GetRequiredService<IInboxRepository>();

                eventIds = await repository.GetPendingIdsAsync(limit: 50, cancellationToken: stoppingToken);
            }
            catch (Exception ex) when (stoppingToken.IsCancellationRequested == false)
            {
                if (logger.IsEnabled(LogLevel.Error))
                    logger.LogError(ex, "Unable to get inbox-messages");

                continue;
            }

            foreach (var eventId in eventIds)
            {
                try
                {
                    await using var scope = scopeFactory.CreateAsyncScope();
                    var handler = scope.ServiceProvider.GetRequiredService<ProcessInboxMessageHandler>();

                    await handler.HandleAsync(eventId, stoppingToken);
                }
                catch (Exception ex) when (stoppingToken.IsCancellationRequested == false)
                {
                    if (logger.IsEnabled(LogLevel.Error))
                        logger.LogError(ex, "Process of inbox-message {EventId} failed", eventId);
                }
            }
        }
    }
}

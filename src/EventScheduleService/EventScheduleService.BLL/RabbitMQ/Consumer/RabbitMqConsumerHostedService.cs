using EventScheduleService.ABS.IServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NestSpace.Contracts.Events.Space;
using NestSpace.Contracts.Messaging;

namespace EventScheduleService.BLL.RabbitMQ.Consumer;

public class RabbitMqConsumerHostedService(
    RabbitMqConsumer consumer,
    ILogger<RabbitMqConsumerHostedService> logger,
    IServiceScopeFactory scopeFactory) : IHostedService
{
    private const long ManageEventsFlag = 1L << 10;
    private const long AllPermissions   = ~0L;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _ = consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceCreateEvent>
        {
            QueueName = QueueNames.Schedule.SpaceCreate,
            ExchangeName = Exchanges.Space,
            RoutingKey = RoutingKeys.SpaceCreate,
            HandleEvent = HandleSpaceCreatedAsync
        });

        _ = consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceDeletedEvent>
        {
            QueueName = QueueNames.Schedule.SpaceDeleted,
            ExchangeName = Exchanges.Space,
            RoutingKey = RoutingKeys.SpaceDeleted,
            HandleEvent = HandleSpaceDeletedAsync
        });

        _ = consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceMemberRoleChangedEvent>
        {
            QueueName = QueueNames.Schedule.SpaceMemberRoleChanged,
            ExchangeName = Exchanges.Space,
            RoutingKey = RoutingKeys.SpaceMemberRoleChanged,
            HandleEvent = HandleMemberRoleChangedAsync
        });

        _ = consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceMemberRemovedEvent>
        {
            QueueName = QueueNames.Schedule.SpaceMemberRemoved,
            ExchangeName = Exchanges.Space,
            RoutingKey = RoutingKeys.SpaceMemberRemoved,
            HandleEvent = HandleMemberRemovedAsync
        });

        return Task.CompletedTask;
    }

    private async Task HandleSpaceCreatedAsync(SpaceCreateEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var moderatorService = scope.ServiceProvider.GetRequiredService<IEventModeratorService>();

        await moderatorService.UpsertAsync(evt.SpaceId, evt.CreatorId);
        logger.LogInformation("EventModerator created for creator: Space={SpaceId}, User={UserId}", evt.SpaceId, evt.CreatorId);
    }

    private async Task HandleSpaceDeletedAsync(SpaceDeletedEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var eventService = scope.ServiceProvider.GetRequiredService<IEventService>();
        var soloEventService = scope.ServiceProvider.GetRequiredService<ISoloEventService>();
        var regularEventService = scope.ServiceProvider.GetRequiredService<IRegularEventService>();

        logger.LogInformation("Received SpaceDeletedEvent: {SpaceId}", evt.SpaceId);

        await soloEventService.DeleteSoloEventsBySpaceIdAsync(evt.SpaceId);
        await regularEventService.DeleteRegularEventsBySpaceIdAsync(evt.SpaceId);
        await eventService.DeleteCategoryBySpaceIdAsync(evt.SpaceId);
        await eventService.DeleteTagBySpaceIdAsync(evt.SpaceId);
    }

    private async Task HandleMemberRoleChangedAsync(SpaceMemberRoleChangedEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var moderatorService = scope.ServiceProvider.GetRequiredService<IEventModeratorService>();

        var hasManageEvents = evt.NewPermissions == AllPermissions
            || (evt.NewPermissions & ManageEventsFlag) == ManageEventsFlag;

        if (hasManageEvents)
        {
            await moderatorService.UpsertAsync(evt.SpaceId, evt.UserId);
            logger.LogInformation("EventModerator upserted: Space={SpaceId}, User={UserId}", evt.SpaceId, evt.UserId);
        }
        else
        {
            await moderatorService.DeleteAsync(evt.SpaceId, evt.UserId);
            logger.LogInformation("EventModerator removed (no ManageEvents): Space={SpaceId}, User={UserId}", evt.SpaceId, evt.UserId);
        }
    }

    private async Task HandleMemberRemovedAsync(SpaceMemberRemovedEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var moderatorService = scope.ServiceProvider.GetRequiredService<IEventModeratorService>();

        await moderatorService.DeleteAsync(evt.SpaceId, evt.UserId);
        logger.LogInformation("EventModerator removed (member left space): Space={SpaceId}, User={UserId}", evt.SpaceId, evt.UserId);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Stopping RabbitMQ consumer...");
        _ = consumer.StopAsync();
        return Task.CompletedTask;
    }
}

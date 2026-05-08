using ChatNotifyService.ABS;
using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Enums;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.BLL.RabbitMQ.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ChatNotifyService.BLL.RabbitMQ.Consumer;

public class RabbitMqConsumerHostedService(
    RabbitMqConsumer consumer,
    ILogger<RabbitMqConsumerHostedService> logger,
    IServiceScopeFactory scopeFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting RabbitMQ consumers...");

        await consumer.StartConsumingAsync(new RabbitMqSubscription<ChatCreateEvent>
        {
            QueueName = "chat.queue",
            ExchangeName = "chat.exchange",
            RoutingKey = "chat.create",
            HandleEvent = HandleSpaceCreationAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<DeleteSpaceEvent>
        {
            QueueName = "chat.space.deleted",
            ExchangeName = "space.exchange",
            RoutingKey = "space.deleted",
            HandleEvent = HandleSpaceDeletionAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceActivityLogEvent>
        {
            QueueName = "chat.space.activity.log",
            ExchangeName = "log.exchange",
            RoutingKey = "space.activity.log",
            HandleEvent = HandleActivityLogAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceMemberRemovedEvent>
        {
            QueueName = "chat.space.member.removed",
            ExchangeName = "space.exchange",
            RoutingKey = "space.member.removed",
            HandleEvent = HandleMemberRemovedAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<ScheduleEventReminderEvent>
        {
            QueueName = "chat.schedule.event.reminder",
            ExchangeName = "schedule.exchange",
            RoutingKey = "schedule.event.reminder",
            HandleEvent = HandleScheduleEventReminderAsync
        });
    }

    private async Task HandleSpaceCreationAsync(ChatCreateEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var chatService = scope.ServiceProvider.GetRequiredService<IChatService>();

        logger.LogInformation("ChatCreateEvent: SpaceId={SpaceId}", evt.SpaceId);

        await chatService.CreateChatAsync(new ChatCreateDto
        {
            SpaceId = evt.SpaceId,
            Name = "Main Chat",
            Members = new List<MemberCreateDto>
            {
                new() { MemberId = evt.MemberId, PermissionLevel = PermissionLevel.Admin }
            }
        });

        logger.LogInformation("Chat created for SpaceId={SpaceId}", evt.SpaceId);
    }

    private async Task HandleSpaceDeletionAsync(DeleteSpaceEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var chatService = scope.ServiceProvider.GetRequiredService<IChatService>();

        logger.LogInformation("DeleteSpaceEvent: SpaceId={SpaceId}", evt.SpaceId);

        await chatService.DeleteChatsBySpaceIdAsync(evt.SpaceId);
    }

    private async Task HandleActivityLogAsync(SpaceActivityLogEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var activityLogService = scope.ServiceProvider.GetRequiredService<ISpaceActivityLogService>();

        await activityLogService.CreateActivityLogAsync(new SpaceActivityLogCreateDto
        {
            SpaceId = evt.SpaceId,
            Type = evt.Type,
            Description = evt.Description
        });
    }

    private async Task HandleMemberRemovedAsync(SpaceMemberRemovedEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var chatService = scope.ServiceProvider.GetRequiredService<IChatService>();

        logger.LogInformation("SpaceMemberRemoved: UserId={UserId}, SpaceId={SpaceId}", evt.UserId, evt.SpaceId);

        await chatService.RemoveMemberFromChatsAsync(evt.SpaceId, evt.UserId);
    }

    private async Task HandleScheduleEventReminderAsync(ScheduleEventReminderEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var notifRepo = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
        var hubService = scope.ServiceProvider.GetRequiredService<INotificationHubService>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();

        logger.LogInformation("ScheduleEventReminder: EventId={EventId}, Attendees={Count}",
            evt.EventId, evt.AttendeeIds.Count);

        foreach (var attendeeId in evt.AttendeeIds)
        {
            if (await notifRepo.ExistsTodayAsync(attendeeId, NotificationTypes.ScheduleEventSoon, evt.EventId.ToString()))
                continue;

            var notification = new Notification
            {
                UserId = attendeeId,
                SpaceId = evt.SpaceId,
                Title = "Незабаром подія",
                Content = evt.EventTitle,
                Type = NotificationTypes.ScheduleEventSoon,
                IsRead = false,
                CreatedAt = dateTimeProvider.UtcNow.DateTime,
                Metadata = new Dictionary<string, string> { ["referenceId"] = evt.EventId.ToString() }
            };

            await notifRepo.CreateAsync(notification);
            await hubService.SendNotificationAsync(attendeeId, notification);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Stopping RabbitMQ consumer...");
        _ = consumer.StopAsync();
        return Task.CompletedTask;
    }
}

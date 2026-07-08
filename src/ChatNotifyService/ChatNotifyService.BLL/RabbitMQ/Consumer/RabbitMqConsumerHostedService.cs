using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Enums;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.IServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NestSpace.Contracts.Events.Schedule;
using NestSpace.Contracts.Events.Space;
using NestSpace.Contracts.Messaging;

namespace ChatNotifyService.BLL.RabbitMQ.Consumer;

public class RabbitMqConsumerHostedService(
    RabbitMqConsumer consumer,
    ILogger<RabbitMqConsumerHostedService> logger,
    IServiceScopeFactory scopeFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting RabbitMQ consumers...");

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceCreateEvent>
        {
            QueueName    = QueueNames.Chat.SpaceCreate,
            ExchangeName = Exchanges.Space,
            RoutingKey   = RoutingKeys.SpaceCreate,
            HandleEvent  = HandleSpaceCreationAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceDeletedEvent>
        {
            QueueName    = QueueNames.Chat.SpaceDeleted,
            ExchangeName = Exchanges.Space,
            RoutingKey   = RoutingKeys.SpaceDeleted,
            HandleEvent  = HandleSpaceDeletionAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceActivityLogEvent>
        {
            QueueName    = QueueNames.Chat.SpaceActivityLog,
            ExchangeName = Exchanges.Log,
            RoutingKey   = RoutingKeys.SpaceActivityLog,
            HandleEvent  = HandleActivityLogAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceMemberAddedEvent>
        {
            QueueName    = QueueNames.Chat.SpaceMemberAdded,
            ExchangeName = Exchanges.Space,
            RoutingKey   = RoutingKeys.SpaceMemberAdded,
            HandleEvent  = HandleMemberAddedAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SpaceMemberRemovedEvent>
        {
            QueueName    = QueueNames.Chat.SpaceMemberRemoved,
            ExchangeName = Exchanges.Space,
            RoutingKey   = RoutingKeys.SpaceMemberRemoved,
            HandleEvent  = HandleMemberRemovedAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<ScheduleEventReminderEvent>
        {
            QueueName    = QueueNames.Chat.ScheduleEventReminder,
            ExchangeName = Exchanges.Schedule,
            RoutingKey   = RoutingKeys.ScheduleEventReminder,
            HandleEvent  = HandleScheduleEventReminderAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SoloEventCreatedEvent>
        {
            QueueName    = QueueNames.Chat.SoloEventCreated,
            ExchangeName = Exchanges.Schedule,
            RoutingKey   = RoutingKeys.SoloEventCreated,
            HandleEvent  = HandleSoloEventCreatedAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SoloEventUpdatedEvent>
        {
            QueueName    = QueueNames.Chat.SoloEventUpdated,
            ExchangeName = Exchanges.Schedule,
            RoutingKey   = RoutingKeys.SoloEventUpdated,
            HandleEvent  = HandleSoloEventUpdatedAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<SoloEventDeletedEvent>
        {
            QueueName    = QueueNames.Chat.SoloEventDeleted,
            ExchangeName = Exchanges.Schedule,
            RoutingKey   = RoutingKeys.SoloEventDeleted,
            HandleEvent  = HandleSoloEventDeletedAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<RegularEventCreatedEvent>
        {
            QueueName    = QueueNames.Chat.RegularEventCreated,
            ExchangeName = Exchanges.Schedule,
            RoutingKey   = RoutingKeys.RegularEventCreated,
            HandleEvent  = HandleRegularEventCreatedAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<RegularEventUpdatedEvent>
        {
            QueueName    = QueueNames.Chat.RegularEventUpdated,
            ExchangeName = Exchanges.Schedule,
            RoutingKey   = RoutingKeys.RegularEventUpdated,
            HandleEvent  = HandleRegularEventUpdatedAsync
        });

        await consumer.StartConsumingAsync(new RabbitMqSubscription<RegularEventDeletedEvent>
        {
            QueueName    = QueueNames.Chat.RegularEventDeleted,
            ExchangeName = Exchanges.Schedule,
            RoutingKey   = RoutingKeys.RegularEventDeleted,
            HandleEvent  = HandleRegularEventDeletedAsync
        });
    }


    private async Task HandleSpaceCreationAsync(SpaceCreateEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var chatService = scope.ServiceProvider.GetRequiredService<IChatService>();

        logger.LogInformation("SpaceCreateEvent: SpaceId={SpaceId}", evt.SpaceId);

        var members = new List<MemberCreateDto>
        {
            new() { MemberId = evt.CreatorId, PermissionLevel = PermissionLevel.Admin }
        };

        members.AddRange(evt.MemberIds
            .Where(id => id != evt.CreatorId)
            .Select(id => new MemberCreateDto { MemberId = id, PermissionLevel = PermissionLevel.Member }));

        var defaultChatName = evt.Language?.StartsWith("uk", StringComparison.OrdinalIgnoreCase) == true
            ? "Загальний"
            : "General";

        await chatService.CreateChatAsync(new ChatCreateDto
        {
            SpaceId  = evt.SpaceId,
            Name     = defaultChatName,
            ChatType = ChatType.General,
            Members  = members
        });

        logger.LogInformation("Chat created for SpaceId={SpaceId}", evt.SpaceId);
    }

    private async Task HandleSpaceDeletionAsync(SpaceDeletedEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var chatService     = scope.ServiceProvider.GetRequiredService<IChatService>();
        var membershipRepo  = scope.ServiceProvider.GetRequiredService<ISpaceMembershipRepository>();

        logger.LogInformation("SpaceDeletedEvent: SpaceId={SpaceId}", evt.SpaceId);

        await chatService.DeleteChatsBySpaceIdAsync(evt.SpaceId);
        await membershipRepo.DeleteBySpaceAsync(evt.SpaceId);
    }

    private async Task HandleActivityLogAsync(SpaceActivityLogEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var activityLogService = scope.ServiceProvider.GetRequiredService<ISpaceActivityLogService>();
        var broadcaster        = scope.ServiceProvider.GetRequiredService<IRealtimeBroadcaster>();

        await activityLogService.CreateActivityLogAsync(new SpaceActivityLogCreateDto
        {
            SpaceId  = evt.SpaceId,
            MemberId = evt.MemberId,
            Type     = evt.Type,
            Params   = evt.Params
        });

        await broadcaster.BroadcastSpaceActivityAsync(evt);
    }

    private async Task HandleMemberAddedAsync(SpaceMemberAddedEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var membershipRepo = scope.ServiceProvider.GetRequiredService<ISpaceMembershipRepository>();
        var chatService    = scope.ServiceProvider.GetRequiredService<IChatService>();

        await membershipRepo.UpsertAsync(evt.SpaceId, evt.UserId, evt.AddedAt.UtcDateTime);
        logger.LogInformation("Membership cached: Space={SpaceId}, User={UserId}", evt.SpaceId, evt.UserId);

        // Auto-join the new member to all General/Announcement chats
        await chatService.AddMemberToAutoJoinChatsAsync(evt.SpaceId, evt.UserId);
        logger.LogInformation("Auto-joined User={UserId} to auto-join chats in Space={SpaceId}", evt.UserId, evt.SpaceId);
    }

    private async Task HandleMemberRemovedAsync(SpaceMemberRemovedEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var chatService    = scope.ServiceProvider.GetRequiredService<IChatService>();
        var membershipRepo = scope.ServiceProvider.GetRequiredService<ISpaceMembershipRepository>();

        logger.LogInformation("SpaceMemberRemoved: UserId={UserId}, SpaceId={SpaceId}", evt.UserId, evt.SpaceId);

        await chatService.RemoveMemberFromChatsAsync(evt.SpaceId, evt.UserId);
        await membershipRepo.DeleteAsync(evt.SpaceId, evt.UserId);
    }


    private async Task HandleScheduleEventReminderAsync(ScheduleEventReminderEvent evt)
    {
        using var scope = scopeFactory.CreateScope();
        var notifRepo        = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
        var hubService       = scope.ServiceProvider.GetRequiredService<INotificationHubService>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();

        logger.LogInformation("ScheduleEventReminder: EventId={EventId}, Attendees={Count}",
            evt.EventId, evt.AttendeeIds.Count);

        foreach (var attendeeId in evt.AttendeeIds)
        {
            if (await notifRepo.ExistsTodayAsync(attendeeId, NotificationTypes.ScheduleEventSoon, evt.EventId.ToString()))
            {
                continue;
            }

            var notification = new Notification
            {
                UserId    = attendeeId,
                SpaceId   = evt.SpaceId,
                Title     = "notifications.scheduleEventSoon",
                Content   = evt.EventTitle,
                Type      = NotificationTypes.ScheduleEventSoon,
                IsRead    = false,
                CreatedAt = dateTimeProvider.UtcNow.UtcDateTime,
                Metadata  = new Dictionary<string, string> { ["referenceId"] = evt.EventId.ToString() }
            };

            await notifRepo.CreateAsync(notification);
            await hubService.SendNotificationAsync(attendeeId, notification);
        }
    }


    private async Task HandleSoloEventCreatedAsync(SoloEventCreatedEvent evt)
    {
        logger.LogInformation("SoloEventCreated: EventId={EventId}, SpaceId={SpaceId}", evt.EventId, evt.SpaceId);
        await NotifySpaceMembersAsync(
            evt.SpaceId,
            title: "notifications.soloEventCreated",
            content: evt.Title,
            type: NotificationTypes.SoloEventCreated,
            referenceId: evt.EventId.ToString());
    }

    private async Task HandleSoloEventUpdatedAsync(SoloEventUpdatedEvent evt)
    {
        logger.LogInformation("SoloEventUpdated: EventId={EventId}, SpaceId={SpaceId}", evt.EventId, evt.SpaceId);
        await NotifySpaceMembersAsync(
            evt.SpaceId,
            title: "notifications.soloEventUpdated",
            content: evt.Title,
            type: NotificationTypes.SoloEventUpdated,
            referenceId: evt.EventId.ToString());
    }

    private async Task HandleSoloEventDeletedAsync(SoloEventDeletedEvent evt)
    {
        logger.LogInformation("SoloEventDeleted: EventId={EventId}, SpaceId={SpaceId}", evt.EventId, evt.SpaceId);
        await NotifySpaceMembersAsync(
            evt.SpaceId,
            title: "notifications.soloEventDeleted",
            content: evt.EventId.ToString(),
            type: NotificationTypes.SoloEventDeleted,
            referenceId: evt.EventId.ToString());
    }


    private async Task HandleRegularEventCreatedAsync(RegularEventCreatedEvent evt)
    {
        logger.LogInformation("RegularEventCreated: EventId={EventId}, SpaceId={SpaceId}", evt.EventId, evt.SpaceId);
        await NotifySpaceMembersAsync(
            evt.SpaceId,
            title: "notifications.regularEventCreated",
            content: evt.Title,
            type: NotificationTypes.RegularEventCreated,
            referenceId: evt.EventId.ToString());
    }

    private async Task HandleRegularEventUpdatedAsync(RegularEventUpdatedEvent evt)
    {
        logger.LogInformation("RegularEventUpdated: EventId={EventId}, SpaceId={SpaceId}", evt.EventId, evt.SpaceId);
        await NotifySpaceMembersAsync(
            evt.SpaceId,
            title: "notifications.regularEventUpdated",
            content: evt.Title,
            type: NotificationTypes.RegularEventUpdated,
            referenceId: evt.EventId.ToString());
    }

    private async Task HandleRegularEventDeletedAsync(RegularEventDeletedEvent evt)
    {
        logger.LogInformation("RegularEventDeleted: EventId={EventId}, SpaceId={SpaceId}", evt.EventId, evt.SpaceId);
        await NotifySpaceMembersAsync(
            evt.SpaceId,
            title: "notifications.regularEventDeleted",
            content: evt.EventId.ToString(),
            type: NotificationTypes.RegularEventDeleted,
            referenceId: evt.EventId.ToString());
    }


    private async Task NotifySpaceMembersAsync(
        Guid spaceId, string title, string content, string type, string referenceId)
    {
        using var scope = scopeFactory.CreateScope();
        var membershipRepo   = scope.ServiceProvider.GetRequiredService<ISpaceMembershipRepository>();
        var notifRepo        = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
        var hubService       = scope.ServiceProvider.GetRequiredService<INotificationHubService>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();

        var memberIds = await membershipRepo.GetUserIdsBySpaceAsync(spaceId);

        foreach (var userId in memberIds)
        {
            var notification = new Notification
            {
                UserId    = userId,
                SpaceId   = spaceId,
                Title     = title,
                Content   = content,
                Type      = type,
                IsRead    = false,
                CreatedAt = dateTimeProvider.UtcNow.UtcDateTime,
                Metadata  = new Dictionary<string, string> { ["referenceId"] = referenceId }
            };

            await notifRepo.CreateAsync(notification);
            await hubService.SendNotificationAsync(userId, notification);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Stopping RabbitMQ consumer...");
        _ = consumer.StopAsync();
        return Task.CompletedTask;
    }
}

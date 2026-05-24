using EventScheduleService.ABS.IHelpers;
using EventScheduleService.ABS.IRepositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NestSpace.Contracts.Events.Schedule;
using NestSpace.Contracts.Messaging;

namespace EventScheduleService.BLL.RabbitMQ;

public class EventReminderHostedService(
    IServiceScopeFactory scopeFactory,
    ILogger<EventReminderHostedService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval      = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan ReminderWindow = TimeSpan.FromMinutes(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("EventReminderHostedService started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SendRemindersAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while sending event reminders.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task SendRemindersAsync()
    {
        using var scope = scopeFactory.CreateScope();

        var soloEventRepo    = scope.ServiceProvider.GetRequiredService<ISoloEventRepository>();
        var moderatorRepo    = scope.ServiceProvider.GetRequiredService<IEventModeratorRepository>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();
        var publisher        = scope.ServiceProvider.GetRequiredService<IEventPublisher>();

        var now  = dateTimeProvider.UtcNow.UtcDateTime;
        var from = now;
        var to   = now.Add(ReminderWindow);

        var upcomingEvents = await soloEventRepo.GetUpcomingAsync(from, to);

        foreach (var soloEvent in upcomingEvents)
        {
            var attendeeIds = await moderatorRepo.GetUserIdsBySpaceAsync(soloEvent.SpaceId);
            if (attendeeIds.Count == 0)
            {
                continue;
            }

            await publisher.PublishAsync(
                new ScheduleEventReminderEvent
                {
                    EventId        = soloEvent.Id,
                    SpaceId        = soloEvent.SpaceId,
                    EventTitle     = soloEvent.Title,
                    EventStartTime = new DateTimeOffset(soloEvent.StartDate, TimeSpan.Zero),
                    AttendeeIds    = [..attendeeIds]
                },
                routingKey: RoutingKeys.ScheduleEventReminder,
                exchangeName: Exchanges.Schedule);

            logger.LogInformation(
                "Reminder published: EventId={EventId}, Attendees={Count}",
                soloEvent.Id, attendeeIds.Count);
        }
    }
}

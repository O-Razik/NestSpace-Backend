using ChatNotifyService.ABS;
using ChatNotifyService.ABS.Enums;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.ABS.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ChatNotifyService.BLL.Jobs;

public class TaskDeadlineNotificationJob(
    IServiceScopeFactory scopeFactory,
    ILogger<TaskDeadlineNotificationJob> logger,
    IConfiguration configuration,
    IDateTimeProvider dateTimeProvider) : BackgroundService
{
    private readonly int _runAtHour = int.TryParse(configuration["NotificationJob:TaskDeadlineHour"], out var h) ? h : 9;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = TimeUntilNextRun();
            logger.LogInformation("TaskDeadlineJob: next run in {Delay}", delay);

            await Task.Delay(delay, stoppingToken);
            await CheckDeadlinesAsync(stoppingToken);
        }
    }

    private TimeSpan TimeUntilNextRun()
    {
        var now = dateTimeProvider.UtcNow;
        var next = now.Date.AddHours(_runAtHour);
        if (next <= now)
        {
            next = next.AddDays(1);
        }
        return next - now;
    }

    private async Task CheckDeadlinesAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var taskRepo = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
        var notifRepo = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
        var hubService = scope.ServiceProvider.GetRequiredService<INotificationHubService>();

        var today = dateTimeProvider.UtcNow.UtcDateTime.Date;
        var tasks = (await taskRepo.GetDueTodayAsync(today)).ToList();

        logger.LogInformation("TaskDeadlineJob: found {Count} tasks due today", tasks.Count);

        foreach (var task in tasks)
        {
            var recipientId = task.AuthorId;
            if (recipientId == Guid.Empty) continue;

            if (await notifRepo.ExistsTodayAsync(recipientId, NotificationTypes.TaskDeadline, task.Id.ToString()))
                continue;

            var notification = new Notification
            {
                UserId = recipientId,
                SpaceId = task.SpaceId,
                Title = "notifications.taskDeadline",
                Content = task.Title,
                Type = NotificationTypes.TaskDeadline,
                IsRead = false,
                CreatedAt = dateTimeProvider.UtcNow.UtcDateTime,
                Metadata = new Dictionary<string, string> { ["referenceId"] = task.Id.ToString() }
            };

            await notifRepo.CreateAsync(notification);
            await hubService.SendNotificationAsync(recipientId, notification);
        }
    }
}

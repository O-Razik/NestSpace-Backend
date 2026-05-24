using ChatNotifyService.ABS.IServices;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace ChatNotifyService.BLL.Services;

public class NotificationHubService(IHubContext<NotificationHub> hubContext) : INotificationHubService
{
    public async Task SendNotificationAsync(Guid userId, Notification notification)
    {
        await hubContext.Clients
            .Group($"user:{userId}")
            .SendAsync("NotificationReceived", notification);
    }
}

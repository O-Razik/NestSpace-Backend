using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IServices;

public interface INotificationHubService
{
    Task SendNotificationAsync(Guid userId, Notification notification);
}

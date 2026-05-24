using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IServices;

public interface INotificationService
{
    Task<IEnumerable<Notification>> GetNotificationsAsync(Guid userId, int page, int pageSize);
    Task<IEnumerable<Notification>> GetNotificationsBySpaceAsync(Guid userId, Guid spaceId, int page, int pageSize);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task<int> GetUnreadCountBySpaceAsync(Guid userId, Guid spaceId);
    Task<Notification> CreateNotificationAsync(NotificationCreateDto dto);
    Task<bool> MarkAsReadAsync(Guid notificationId);
    Task<int> MarkAllAsReadAsync(Guid userId);
    Task<int> MarkAllAsReadBySpaceAsync(Guid userId, Guid spaceId);
    Task<bool> DeleteNotificationAsync(Guid notificationId);
}

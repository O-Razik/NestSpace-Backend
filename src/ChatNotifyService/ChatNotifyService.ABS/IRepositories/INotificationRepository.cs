using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IRepositories;

public interface INotificationRepository
{
    Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId, int page, int pageSize);
    Task<IEnumerable<Notification>> GetBySpaceIdAsync(Guid userId, Guid spaceId, int page, int pageSize);
    Task<Notification> CreateAsync(Notification notification);
    Task<bool> ExistsTodayAsync(Guid userId, string type, string referenceId);
    Task<bool> MarkAsReadAsync(Guid notificationId);
    Task<int> MarkAllAsReadAsync(Guid userId);
    Task<int> MarkAllAsReadBySpaceAsync(Guid userId, Guid spaceId);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task<int> GetUnreadCountBySpaceAsync(Guid userId, Guid spaceId);
    Task<bool> DeleteAsync(Guid notificationId);
}

using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;

namespace ChatNotifyService.BLL.Services;

public class NotificationService(
    INotificationRepository notificationRepository) : INotificationService
{
    private const int MaxPageSize = 100;

    public async Task<IEnumerable<Notification>> GetNotificationsAsync(Guid userId, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(userId);
        Guard.AgainstOutOfRange(page, 1, int.MaxValue);
        Guard.AgainstOutOfRange(pageSize, 1, MaxPageSize);
        return await notificationRepository.GetByUserIdAsync(userId, page, pageSize);
    }

    public async Task<IEnumerable<Notification>> GetNotificationsBySpaceAsync(Guid userId, Guid spaceId, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(userId);
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstOutOfRange(page, 1, int.MaxValue);
        Guard.AgainstOutOfRange(pageSize, 1, MaxPageSize);
        return await notificationRepository.GetBySpaceIdAsync(userId, spaceId, page, pageSize);
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        Guard.AgainstEmptyGuid(userId);
        return await notificationRepository.GetUnreadCountAsync(userId);
    }

    public async Task<int> GetUnreadCountBySpaceAsync(Guid userId, Guid spaceId)
    {
        Guard.AgainstEmptyGuid(userId);
        Guard.AgainstEmptyGuid(spaceId);
        return await notificationRepository.GetUnreadCountBySpaceAsync(userId, spaceId);
    }

    public async Task<Notification> CreateNotificationAsync(NotificationCreateDto dto)
    {
        Guard.AgainstNull(dto);
        Guard.AgainstEmptyGuid(dto.UserId);
        Guard.AgainstNullOrWhiteSpace(dto.Title);
        return await notificationRepository.CreateAsync(dto.ToEntity());
    }

    public async Task<bool> MarkAsReadAsync(Guid notificationId)
    {
        Guard.AgainstEmptyGuid(notificationId);
        return await notificationRepository.MarkAsReadAsync(notificationId);
    }

    public async Task<int> MarkAllAsReadAsync(Guid userId)
    {
        Guard.AgainstEmptyGuid(userId);
        return await notificationRepository.MarkAllAsReadAsync(userId);
    }

    public async Task<int> MarkAllAsReadBySpaceAsync(Guid userId, Guid spaceId)
    {
        Guard.AgainstEmptyGuid(userId);
        Guard.AgainstEmptyGuid(spaceId);
        return await notificationRepository.MarkAllAsReadBySpaceAsync(userId, spaceId);
    }

    public async Task<bool> DeleteNotificationAsync(Guid notificationId)
    {
        Guard.AgainstEmptyGuid(notificationId);
        return await notificationRepository.DeleteAsync(notificationId);
    }
}

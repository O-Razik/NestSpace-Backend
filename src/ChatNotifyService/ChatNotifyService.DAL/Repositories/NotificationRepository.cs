using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class NotificationRepository(ChatNotifyDbContext context) : INotificationRepository
{
    public async Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId, int page, int pageSize)
    {
        return await context.Notifications
            .Find(n => n.UserId == userId)
            .SortByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetBySpaceIdAsync(Guid userId, Guid spaceId, int page, int pageSize)
    {
        return await context.Notifications
            .Find(n => n.UserId == userId && n.SpaceId == spaceId)
            .SortByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<Notification?> GetByIdAsync(Guid notificationId)
    {
        return await context.Notifications.Find(n => n.Id == notificationId).FirstOrDefaultAsync();
    }

    public async Task<Notification> CreateAsync(Notification notification)
    {
        await context.Notifications.InsertOneAsync(notification);
        return notification;
    }

    public async Task<bool> MarkAsReadAsync(Guid notificationId)
    {
        var update = Builders<Notification>.Update.Set(n => n.IsRead, true);
        var result = await context.Notifications.UpdateOneAsync(n => n.Id == notificationId, update);
        return result.ModifiedCount > 0;
    }

    public async Task<int> MarkAllAsReadAsync(Guid userId)
    {
        var update = Builders<Notification>.Update.Set(n => n.IsRead, true);
        var result = await context.Notifications.UpdateManyAsync(
            n => n.UserId == userId && !n.IsRead, update);
        return (int)result.ModifiedCount;
    }

    public async Task<int> MarkAllAsReadBySpaceAsync(Guid userId, Guid spaceId)
    {
        var update = Builders<Notification>.Update.Set(n => n.IsRead, true);
        var result = await context.Notifications.UpdateManyAsync(
            n => n.UserId == userId && n.SpaceId == spaceId && !n.IsRead, update);
        return (int)result.ModifiedCount;
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        return (int)await context.Notifications
            .CountDocumentsAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task<int> GetUnreadCountBySpaceAsync(Guid userId, Guid spaceId)
    {
        return (int)await context.Notifications
            .CountDocumentsAsync(n => n.UserId == userId && n.SpaceId == spaceId && !n.IsRead);
    }

    public async Task<bool> ExistsTodayAsync(Guid userId, string type, string referenceId)
    {
        var today = DateTime.UtcNow.Date;
        var filter = Builders<Notification>.Filter.And(
            Builders<Notification>.Filter.Eq(n => n.UserId, userId),
            Builders<Notification>.Filter.Eq(n => n.Type, type),
            Builders<Notification>.Filter.Gte(n => n.CreatedAt, today),
            Builders<Notification>.Filter.Eq("Metadata.referenceId", referenceId));
        return await context.Notifications.Find(filter).AnyAsync();
    }

    public async Task<bool> DeleteAsync(Guid notificationId)
    {
        var result = await context.Notifications.DeleteOneAsync(n => n.Id == notificationId);
        return result.DeletedCount > 0;
    }
}

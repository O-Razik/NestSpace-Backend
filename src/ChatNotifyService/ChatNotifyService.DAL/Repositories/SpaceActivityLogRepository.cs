using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class SpaceActivityLogRepository(ChatNotifyDbContext context) : ISpaceActivityLogRepository
{
    public async Task<IEnumerable<SpaceActivityLog>> GetActivityLogsBySpaceAsync(Guid spaceId, int page, int amount)
    {
        return await context.ActivityLogs
            .Find(log => log.SpaceId == spaceId)
            .SortByDescending(log => log.Timestamp)
            .Skip((page - 1) * amount)
            .Limit(amount)
            .ToListAsync();
    }

    public async Task<SpaceActivityLog> CreateActivityLogAsync(SpaceActivityLog newActivityLog)
    {
        await context.ActivityLogs.InsertOneAsync(newActivityLog);
        return newActivityLog;
    }

    public async Task<bool> DeleteActivityLogsBySpaceIdAsync(Guid spaceId)
    {
        var result = await context.ActivityLogs.DeleteManyAsync(log => log.SpaceId == spaceId);
        return result.DeletedCount > 0;
    }
}

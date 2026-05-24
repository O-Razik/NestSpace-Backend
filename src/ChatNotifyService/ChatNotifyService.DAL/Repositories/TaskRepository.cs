using ChatNotifyService.ABS.Enums;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class TaskRepository(ChatNotifyDbContext context, IDateTimeProvider dateTimeProvider) : ITaskRepository
{
    public async Task<IEnumerable<TaskItem>> GetAllAsync(Guid spaceId, int page, int pageSize)
    {
        return await context.Tasks
            .Find(t => t.SpaceId == spaceId)
            .SortByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetDueTodayAsync(DateTime today)
    {
        var tomorrow = today.AddDays(1);
        return await context.Tasks
            .Find(t => t.DueDate >= today && t.DueDate < tomorrow && t.Status != WorkTaskStatus.Done)
            .ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(Guid taskId)
    {
        return await context.Tasks.Find(t => t.Id == taskId).FirstOrDefaultAsync();
    }

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        task.CreatedAt = dateTimeProvider.UtcNow.UtcDateTime;
        await context.Tasks.InsertOneAsync(task);
        return task;
    }

    public async Task<TaskItem?> UpdateAsync(TaskItem task)
    {
        var result = await context.Tasks.ReplaceOneAsync(t => t.Id == task.Id, task);
        return result.ModifiedCount > 0 ? task : null;
    }

    public async Task<bool> DeleteAsync(Guid taskId)
    {
        var result = await context.Tasks.DeleteOneAsync(t => t.Id == taskId);
        return result.DeletedCount > 0;
    }

    public async Task<bool> DeleteBySpaceIdAsync(Guid spaceId)
    {
        var result = await context.Tasks.DeleteManyAsync(t => t.SpaceId == spaceId);
        return result.DeletedCount > 0;
    }

    public async Task<IEnumerable<TaskItem>> GetByCategoryAsync(Guid spaceId, Guid categoryId, int page, int pageSize)
    {
        return await context.Tasks
            .Find(t => t.SpaceId == spaceId && t.CategoryId == categoryId)
            .SortByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetBySubgroupAsync(Guid spaceId, Guid subgroupId, int page, int pageSize)
    {
        return await context.Tasks
            .Find(t => t.SpaceId == spaceId && t.SubgroupId == subgroupId)
            .SortByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }
}

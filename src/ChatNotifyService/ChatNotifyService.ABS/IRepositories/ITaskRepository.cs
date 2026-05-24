using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IRepositories;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync(Guid spaceId, int page, int pageSize);
    Task<IEnumerable<TaskItem>> GetDueTodayAsync(DateTime today);
    Task<TaskItem?> GetByIdAsync(Guid taskId);
    Task<TaskItem> CreateAsync(TaskItem task);
    Task<TaskItem?> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(Guid taskId);
    Task<bool> DeleteBySpaceIdAsync(Guid spaceId);
    Task<IEnumerable<TaskItem>> GetByCategoryAsync(Guid spaceId, Guid categoryId, int page, int pageSize);
    Task<IEnumerable<TaskItem>> GetBySubgroupAsync(Guid spaceId, Guid subgroupId, int page, int pageSize);
}

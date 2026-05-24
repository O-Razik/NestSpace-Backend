using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IServices;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllTasksAsync(Guid spaceId, int page, int pageSize);
    Task<TaskItem?> GetTaskByIdAsync(Guid taskId);
    Task<TaskItem> CreateTaskAsync(TaskCreateDto dto, Guid memberId);
    Task<TaskItem?> UpdateTaskAsync(Guid taskId, TaskUpdateDto dto, Guid memberId);
    Task<bool> DeleteTaskAsync(Guid taskId, Guid memberId);
    Task<IEnumerable<TaskItem>> GetTasksByCategoryAsync(Guid spaceId, Guid categoryId, int page, int pageSize);
    Task<IEnumerable<TaskItem>> GetTasksBySubgroupAsync(Guid spaceId, Guid subgroupId, int page, int pageSize);
}

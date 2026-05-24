using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Enums;
using ChatNotifyService.ABS.Exceptions;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;

namespace ChatNotifyService.BLL.Services;

public class TaskService(
    ITaskRepository taskRepository,
    IDateTimeProvider dateTimeProvider,
    SpaceActivityLogHelper activityLogHelper) : ITaskService
{
    private const int MaxPageSize = 100;

    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync(Guid spaceId, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > MaxPageSize) pageSize = 20;
        return await taskRepository.GetAllAsync(spaceId, page, pageSize);
    }

    public async Task<TaskItem?> GetTaskByIdAsync(Guid taskId)
    {
        Guard.AgainstEmptyGuid(taskId);
        return await taskRepository.GetByIdAsync(taskId);
    }

    public async Task<TaskItem> CreateTaskAsync(TaskCreateDto dto, Guid memberId)
    {
        Guard.AgainstNull(dto);
        Guard.AgainstNullOrWhiteSpace(dto.Title);
        var created = await taskRepository.CreateAsync(dto.ToEntity(memberId));
        await activityLogHelper.LogTaskCreatedAsync(created.SpaceId, memberId, created.Id, created.Title);
        return created;
    }

    public async Task<TaskItem?> UpdateTaskAsync(Guid taskId, TaskUpdateDto dto, Guid memberId)
    {
        Guard.AgainstEmptyGuid(taskId);
        Guard.AgainstNull(dto);

        var existing = await taskRepository.GetByIdAsync(taskId)
            ?? throw new NotFoundException($"Task {taskId} not found");

        if (dto.Title is not null) existing.Title = dto.Title;
        if (dto.Content is not null) existing.Content = dto.Content;
        if (dto.Status.HasValue) existing.Status = dto.Status.Value;
        if (dto.DueDate.HasValue) existing.DueDate = dto.DueDate.Value.UtcDateTime;
        if (dto.SubTasks is not null)
        {
            existing.SubTasks = dto.SubTasks.Select(s => new SubTask
            {
                Title = s.Title,
                IsCompleted = s.IsCompleted
            }).ToList();
        }
        if (dto.CategoryId.HasValue) existing.CategoryId = dto.CategoryId.Value;

        if (dto.Scope.HasValue)
        {
            existing.Scope = dto.Scope.Value;
            existing.SubgroupId = dto.Scope.Value == TaskScope.Group ? dto.SubgroupId : null;
        }
        else if (existing.Scope == TaskScope.Group && dto.SubgroupId.HasValue)
        {
            existing.SubgroupId = dto.SubgroupId.Value;
        }

        var updated = await taskRepository.UpdateAsync(existing);
        if (updated is not null)
        {
            await activityLogHelper.LogTaskUpdatedAsync(updated.SpaceId, memberId, updated.Id, updated.Title);
        }
        return updated;
    }

    public async Task<bool> DeleteTaskAsync(Guid taskId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(taskId);
        var existing = await taskRepository.GetByIdAsync(taskId);
        var deleted = await taskRepository.DeleteAsync(taskId);
        if (deleted && existing is not null)
        {
            await activityLogHelper.LogTaskDeletedAsync(existing.SpaceId, memberId, existing.Id, existing.Title);
        }
        return deleted;
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByCategoryAsync(Guid spaceId, Guid categoryId, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(categoryId);
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > MaxPageSize) pageSize = 20;
        return await taskRepository.GetByCategoryAsync(spaceId, categoryId, page, pageSize);
    }

    public async Task<IEnumerable<TaskItem>> GetTasksBySubgroupAsync(Guid spaceId, Guid subgroupId, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(subgroupId);
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > MaxPageSize) pageSize = 20;
        return await taskRepository.GetBySubgroupAsync(spaceId, subgroupId, page, pageSize);
    }
}

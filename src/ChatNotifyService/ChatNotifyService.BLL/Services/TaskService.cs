using ChatNotifyService.ABS.Dtos;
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
    IDateTimeProvider dateTimeProvider) : ITaskService
{
    private const int MaxPageSize = 100;

    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync(Guid spaceId, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstOutOfRange(page, 1, int.MaxValue);
        Guard.AgainstOutOfRange(pageSize, 1, MaxPageSize);
        return await taskRepository.GetAllAsync(spaceId, page, pageSize);
    }

    public async Task<TaskItem?> GetTaskByIdAsync(Guid taskId)
    {
        Guard.AgainstEmptyGuid(taskId);
        return await taskRepository.GetByIdAsync(taskId);
    }

    public async Task<TaskItem> CreateTaskAsync(TaskCreateDto dto)
    {
        Guard.AgainstNull(dto);
        Guard.AgainstNullOrWhiteSpace(dto.Title);
        return await taskRepository.CreateAsync(dto.ToEntity());
    }

    public async Task<TaskItem?> UpdateTaskAsync(Guid taskId, TaskUpdateDto dto)
    {
        Guard.AgainstEmptyGuid(taskId);
        Guard.AgainstNull(dto);

        var existing = await taskRepository.GetByIdAsync(taskId)
            ?? throw new NotFoundException($"Task {taskId} not found");

        if (dto.Title is not null) existing.Title = dto.Title;
        if (dto.Content is not null) existing.Content = dto.Content;
        if (dto.Status.HasValue) existing.Status = dto.Status.Value;
        if (dto.DueDate.HasValue) existing.DueDate = dto.DueDate;
        if (dto.AssigneeIds is not null) existing.AssigneeIds = dto.AssigneeIds;
        if (dto.SubTasks is not null)
        {
            existing.SubTasks = dto.SubTasks.Select(s => new SubTask
            {
                Title = s.Title,
                IsCompleted = s.IsCompleted
            }).ToList();
        }

        return await taskRepository.UpdateAsync(existing);
    }

    public async Task<bool> DeleteTaskAsync(Guid taskId)
    {
        Guard.AgainstEmptyGuid(taskId);
        return await taskRepository.DeleteAsync(taskId);
    }
}

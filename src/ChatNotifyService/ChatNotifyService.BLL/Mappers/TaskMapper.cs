using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Enums;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;

namespace ChatNotifyService.BLL.Mappers;

public static class TaskMapper
{
    public static TaskDto ToDto(this TaskItem source)
    {
        Guard.AgainstNull(source);
        return new TaskDto
        {
            Id = source.Id,
            SpaceId = source.SpaceId,
            Title = source.Title,
            Content = source.Content,
            Status = source.Status,
            DueDate = source.DueDate,
            AssigneeIds = source.AssigneeIds,
            SubTasks = source.SubTasks.Select(s => new SubTaskDto
            {
                Title = s.Title,
                IsCompleted = s.IsCompleted
            }).ToList(),
            CreatedAt = source.CreatedAt
        };
    }

    public static TaskItem ToEntity(this TaskDto dto)
    {
        Guard.AgainstNull(dto);
        return new TaskItem
        {
            Id = dto.Id,
            SpaceId = dto.SpaceId,
            Title = dto.Title,
            Content = dto.Content,
            Status = dto.Status,
            DueDate = dto.DueDate,
            AssigneeIds = dto.AssigneeIds,
            SubTasks = dto.SubTasks.Select(s => new SubTask
            {
                Title = s.Title,
                IsCompleted = s.IsCompleted
            }).ToList(),
            CreatedAt = dto.CreatedAt
        };
    }

    public static TaskItem ToEntity(this TaskCreateDto dto)
    {
        Guard.AgainstNull(dto);
        return new TaskItem
        {
            Id = Guid.NewGuid(),
            SpaceId = dto.SpaceId,
            Title = dto.Title,
            Content = dto.Content,
            Status = WorkTaskStatus.ToDo,
            DueDate = dto.DueDate,
            AssigneeIds = dto.AssigneeIds,
        };
    }
}

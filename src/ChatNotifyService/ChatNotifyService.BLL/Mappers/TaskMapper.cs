using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Enums;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using NestSpace.Contracts.Json;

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
            CategoryId = source.CategoryId,
            AuthorId = source.AuthorId,
            Scope = source.Scope,
            SubgroupId = source.Scope == TaskScope.Group ? source.SubgroupId : null,
            Title = source.Title,
            Content = source.Content,
            Status = source.Status,
            DueDate = source.DueDate.ToUtcOffset(),
            SubTasks = source.SubTasks.Select(s => new SubTaskDto
            {
                Title = s.Title,
                IsCompleted = s.IsCompleted
            }).ToList(),
            CreatedAt = source.CreatedAt.ToUtcOffset()
        };
    }

    public static TaskItem ToEntity(this TaskCreateDto dto, Guid authorId)
    {
        Guard.AgainstNull(dto);
        return new TaskItem
        {
            Id = Guid.NewGuid(),
            SpaceId = dto.SpaceId,
            CategoryId = dto.CategoryId,
            AuthorId = authorId,
            Scope = dto.Scope,
            SubgroupId = dto.Scope == TaskScope.Group ? dto.SubgroupId : null,
            Title = dto.Title,
            Content = dto.Content,
            Status = WorkTaskStatus.ToDo,
            DueDate = dto.DueDate.ToUtcDateTime(),
            SubTasks = dto.SubTasks.Select(s => new SubTask
            {
                Title = s.Title,
                IsCompleted = s.IsCompleted
            }).ToList()
        };
    }
}

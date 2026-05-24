using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using NestSpace.Contracts.Json;

namespace ChatNotifyService.BLL.Mappers;

public static class NotificationMapper
{
    public static NotificationDto ToDto(this Notification source)
    {
        Guard.AgainstNull(source);
        return new NotificationDto
        {
            Id = source.Id,
            UserId = source.UserId,
            SpaceId = source.SpaceId,
            Title = source.Title,
            Content = source.Content,
            Type = source.Type,
            IsRead = source.IsRead,
            CreatedAt = source.CreatedAt.ToUtcOffset(),
            Metadata = source.Metadata
        };
    }

    public static Notification ToEntity(this NotificationDto dto)
    {
        Guard.AgainstNull(dto);
        return new Notification
        {
            Id = dto.Id,
            UserId = dto.UserId,
            SpaceId = dto.SpaceId,
            Title = dto.Title,
            Content = dto.Content,
            Type = dto.Type,
            IsRead = dto.IsRead,
            CreatedAt = dto.CreatedAt.ToUtcDateTime(),
            Metadata = dto.Metadata
        };
    }

    public static Notification ToEntity(this NotificationCreateDto dto)
    {
        Guard.AgainstNull(dto);
        return new Notification
        {
            Id = Guid.NewGuid(),
            UserId = dto.UserId,
            SpaceId = dto.SpaceId,
            Title = dto.Title,
            Content = dto.Content,
            Type = dto.Type,
            IsRead = false,
            Metadata = dto.Metadata
        };
    }
}

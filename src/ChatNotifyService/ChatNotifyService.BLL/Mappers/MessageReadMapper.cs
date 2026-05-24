using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using NestSpace.Contracts.Json;

namespace ChatNotifyService.BLL.Mappers;

public static class MessageReadMapper
{
    public static MessageReadDto ToDto(this MessageRead source)
    {
        Guard.AgainstNull(source);
        return new MessageReadDto
        {
            ReaderId = source.ReaderId,
            ReadAt = source.ReadAt.ToUtcOffset()
        };
    }

    public static MessageRead ToEntity(this MessageReadDto dto)
    {
        Guard.AgainstNull(dto);
        return new MessageRead
        {
            ReaderId = dto.ReaderId,
            ReadAt = dto.ReadAt.ToUtcDateTime()
        };
    }
}

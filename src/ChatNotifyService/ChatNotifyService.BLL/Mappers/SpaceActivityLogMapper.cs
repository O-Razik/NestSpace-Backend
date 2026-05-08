using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;

namespace ChatNotifyService.BLL.Mappers;

public static class SpaceActivityLogMapper
{
    public static SpaceActivityLogDto ToDto(this SpaceActivityLog source)
    {
        Guard.AgainstNull(source);
        return new SpaceActivityLogDto
        {
            Id = source.Id,
            SpaceId = source.SpaceId,
            MemberId = source.MemberId,
            Type = source.Type,
            Description = source.Description
        };
    }

    public static SpaceActivityLog ToEntity(this SpaceActivityLogDto dto)
    {
        Guard.AgainstNull(dto);
        return new SpaceActivityLog
        {
            Id = dto.Id,
            SpaceId = dto.SpaceId,
            MemberId = dto.MemberId,
            Type = dto.Type,
            Description = dto.Description
        };
    }

    public static SpaceActivityLog ToEntity(this SpaceActivityLogCreateDto dto)
    {
        Guard.AgainstNull(dto);
        return new SpaceActivityLog
        {
            SpaceId = dto.SpaceId,
            MemberId = dto.MemberId,
            Type = dto.Type,
            Description = dto.Description
        };
    }
}

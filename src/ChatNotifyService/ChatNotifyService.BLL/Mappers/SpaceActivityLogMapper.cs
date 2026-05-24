using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Localization;
using NestSpace.Contracts.Json;

namespace ChatNotifyService.BLL.Mappers;

public static class SpaceActivityLogMapper
{
    public static SpaceActivityLogDto ToDto(this SpaceActivityLog source, ITranslator translator)
    {
        Guard.AgainstNull(source);
        return new SpaceActivityLogDto
        {
            Id = source.Id,
            SpaceId = source.SpaceId,
            MemberId = source.MemberId,
            Type = source.Type,
            Params = source.Params,
            Description = translator.GetWithParams($"log.{source.Type}", source.Params),
            CreatedAt = source.Timestamp.ToUtcOffset()
        };
    }

    public static SpaceActivityLog ToEntity(this SpaceActivityLogCreateDto dto, DateTime timestamp)
    {
        Guard.AgainstNull(dto);
        return new SpaceActivityLog
        {
            SpaceId = dto.SpaceId,
            MemberId = dto.MemberId,
            Type = dto.Type,
            Params = dto.Params,
            Timestamp = timestamp
        };
    }
}

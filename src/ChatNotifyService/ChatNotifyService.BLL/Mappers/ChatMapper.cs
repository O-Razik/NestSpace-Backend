using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;

namespace ChatNotifyService.BLL.Mappers;

public static class ChatMapper
{
    public static ChatDto ToDto(this Chat source)
    {
        Guard.AgainstNull(source);
        return new ChatDto
        {
            Id       = source.Id,
            SpaceId  = source.SpaceId,
            Name     = source.Name,
            ChatType = source.ChatType,
            Members  = source.Members.Select(m => m.ToDto()).ToList()
        };
    }

    public static ChatDtoShort ToShortDto(this Chat source)
    {
        return new ChatDtoShort
        {
            Id       = source.Id,
            SpaceId  = source.SpaceId,
            Name     = source.Name,
            ChatType = source.ChatType
        };
    }

    public static Chat ToEntity(this ChatDtoShort dto)
    {
        return new Chat
        {
            Id       = dto.Id,
            SpaceId  = dto.SpaceId,
            Name     = dto.Name,
            ChatType = dto.ChatType
        };
    }

    public static Chat ToEntity(this ChatCreateDto dto)
    {
        Guard.AgainstNull(dto);
        return new Chat
        {
            Id       = Guid.NewGuid(),
            SpaceId  = dto.SpaceId,
            Name     = dto.Name,
            ChatType = dto.ChatType,
            Members  = dto.Members.Select(memberDto => new ChatMember
            {
                MemberId        = memberDto.MemberId,
                PermissionLevel = memberDto.PermissionLevel
            }).ToList()
        };
    }

    public static Chat ToEntity(this ChatDto dto)
    {
        Guard.AgainstNull(dto);
        return new Chat
        {
            Id       = dto.Id,
            SpaceId  = dto.SpaceId,
            Name     = dto.Name,
            ChatType = dto.ChatType,
            Members  = dto.Members.Select(m => m.ToEntity()).ToList()
        };
    }
}

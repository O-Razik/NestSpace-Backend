using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using NestSpace.Contracts.Json;

namespace ChatNotifyService.BLL.Mappers;

public static class ChatMemberMapper
{
    public static MemberDto ToDto(this ChatMember source)
    {
        Guard.AgainstNull(source);
        return new MemberDto
        {
            MemberId = source.MemberId,
            PermissionLevel = source.PermissionLevel,
            JoinedAt = source.JoinedAt.ToUtcOffset()
        };
    }

    public static MemberDtoShort ToShortDto(this ChatMember source)
    {
        Guard.AgainstNull(source);
        return new MemberDtoShort
        {
            MemberId = source.MemberId,
            PermissionLevel = source.PermissionLevel
        };
    }
    
    public static ChatMember ToEntity(this MemberDto dto)
    {
        Guard.AgainstNull(dto);
        return new ChatMember
        {
            MemberId = dto.MemberId,
            PermissionLevel = dto.PermissionLevel,
            JoinedAt = dto.JoinedAt.ToUtcDateTime()
        };
    }

    public static ChatMember ToEntity(this MemberDtoShort dto)
    {
        Guard.AgainstNull(dto);
        return new ChatMember
        {
            MemberId = dto.MemberId,
            PermissionLevel = dto.PermissionLevel
        };
    }
}

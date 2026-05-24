using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using NestSpace.Contracts.Json;

namespace ChatNotifyService.BLL.Mappers;

public static class MessageMapper
{
    public static MessageDto ToDto(this Message source)
    {
        Guard.AgainstNull(source);
        return new MessageDto
        {
            Id = source.Id,
            ChatId = source.ChatId,
            SenderId = source.SenderId,
            Content = source.Content,
            CreatedAt = source.CreatedAt.ToUtcOffset(),
            ModifiedAt = source.ModifiedAt.ToUtcOffset(),
            IsEdited = source.IsEdited,
            IsDeleted = source.IsDeleted,
            ReplyToMessageId = source.ReplyToMessageId,
            Reads = source.ReadBy.Select(r => r.ToDto()).ToList()
        };
    }

    public static MessageDtoShort ToShortDto(this Message source)
    {
        Guard.AgainstNull(source);
        return new MessageDtoShort
        {
            Id = source.Id,
            ChatId = source.ChatId,
            SenderId = source.SenderId,
            Content = source.Content,
            CreatedAt = source.CreatedAt.ToUtcOffset(),
            ModifiedAt = source.ModifiedAt.ToUtcOffset(),
            IsEdited = source.IsEdited,
            IsDeleted = source.IsDeleted,
            ReplyToMessageId = source.ReplyToMessageId
        };
    }

    public static Message ToEntity(this MessageDtoShort dto)
    {
        Guard.AgainstNull(dto);
        return new Message
        {
            Id = dto.Id,
            ChatId = dto.ChatId,
            SenderId = dto.SenderId,
            Content = dto.Content,
            CreatedAt = dto.CreatedAt.ToUtcDateTime(),
            ModifiedAt = dto.ModifiedAt.ToUtcDateTime(),
            IsEdited = dto.IsEdited,
            IsDeleted = dto.IsDeleted,
            ReplyToMessageId = dto.ReplyToMessageId
        };
    }

    public static Message ToEntity(this MessageCreateDto dto)
    {
        Guard.AgainstNull(dto);
        return new Message
        {
            Id = Guid.NewGuid(),
            ChatId = dto.ChatId,
            SenderId = dto.SenderId,
            Content = dto.Content,
            IsEdited = false,
            IsDeleted = false,
            ReplyToMessageId = dto.ReplyToMessageId
        };
    }
    
    public static Message ToEntity(this MessageDto dto)
    {
        Guard.AgainstNull(dto);
        return new Message
        {
            Id = dto.Id,
            ChatId = dto.ChatId,
            SenderId = dto.SenderId,
            Content = dto.Content,
            CreatedAt = dto.CreatedAt.ToUtcDateTime(),
            ModifiedAt = dto.ModifiedAt.ToUtcDateTime(),
            IsEdited = dto.IsEdited,
            IsDeleted = dto.IsDeleted,
            ReplyToMessageId = dto.ReplyToMessageId,
            ReadBy = dto.Reads.Select(r => r.ToEntity()).ToList()
        };
    }
}

using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;

namespace ChatNotifyService.BLL.Mappers;

public static class NoteMapper
{
    public static NoteDto ToDto(this SimpleNote source)
    {
        Guard.AgainstNull(source);
        return new NoteDto
        {
            Id = source.Id,
            SpaceId = source.SpaceId,
            AuthorId = source.AuthorId,
            Title = source.Title,
            Content = source.Content,
            Tags = source.Tags,
            IsArchived = source.IsArchived,
            CreatedAt = source.CreatedAt,
            LastModified = source.LastModified
        };
    }

    public static SimpleNote ToEntity(this NoteDto dto)
    {
        Guard.AgainstNull(dto);
        return new SimpleNote
        {
            Id = dto.Id,
            SpaceId = dto.SpaceId,
            AuthorId = dto.AuthorId,
            Title = dto.Title,
            Content = dto.Content,
            Tags = dto.Tags,
            IsArchived = dto.IsArchived,
            CreatedAt = dto.CreatedAt,
            LastModified = dto.LastModified
        };
    }

    public static SimpleNote ToEntity(this NoteCreateDto dto, Guid authorId)
    {
        Guard.AgainstNull(dto);
        return new SimpleNote
        {
            Id = Guid.NewGuid(),
            SpaceId = dto.SpaceId,
            AuthorId = authorId,
            Title = dto.Title,
            Content = dto.Content,
            Tags = dto.Tags,
            IsArchived = false,
        };
    }
    
    public static FileNoteDto ToDto(this FileNote source)
    {
        Guard.AgainstNull(source);
        return new FileNoteDto
        {
            Id = source.Id,
            SpaceId = source.SpaceId,
            AuthorId = source.AuthorId,
            FileName = source.FileName,
            ContentType = source.ContentType,
            FileSize = source.FileSize,
            StorageUrl = source.StorageUrl,
            Tags = source.Tags,
            IsArchived = source.IsArchived,
            CreatedAt = source.CreatedAt
        };
    }

    public static FileNote ToEntity(this FileNoteDto dto)
    {
        Guard.AgainstNull(dto);
        return new FileNote
        {
            Id = dto.Id,
            SpaceId = dto.SpaceId,
            AuthorId = dto.AuthorId,
            FileName = dto.FileName,
            ContentType = dto.ContentType,
            FileSize = dto.FileSize,
            StorageUrl = dto.StorageUrl,
            Tags = dto.Tags,
            IsArchived = dto.IsArchived,
            CreatedAt = dto.CreatedAt
        };
    }

    public static FileNote ToEntity(this FileNoteShortDto dto, Guid authorId)
    {
        Guard.AgainstNull(dto);
        return new FileNote
        {
            Id = Guid.NewGuid(),
            SpaceId = dto.SpaceId,
            AuthorId = authorId,
            FileName = dto.FileName,
            ContentType = dto.ContentType,
            FileSize = dto.FileSize,
            StorageUrl = dto.StorageUrl,
            Tags = dto.Tags,
            IsArchived = false,
        };
    }
}

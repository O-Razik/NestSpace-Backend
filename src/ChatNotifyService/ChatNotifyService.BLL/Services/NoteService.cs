using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Exceptions;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;

namespace ChatNotifyService.BLL.Services;

public class NoteService(
    ISimpleNoteRepository noteRepository,
    IFileNoteRepository fileNoteRepository,
    IFileStorageService fileStorageService,
    IDateTimeProvider dateTimeProvider) : INoteService
{
    private const int MaxPageSize = 100;

    public async Task<IEnumerable<SimpleNote>> GetAllNotesAsync(Guid spaceId, bool includeArchived, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstOutOfRange(page, 1, int.MaxValue);
        Guard.AgainstOutOfRange(pageSize, 1, MaxPageSize);
        return await noteRepository.GetAllAsync(spaceId, includeArchived, page, pageSize);
    }

    public async Task<SimpleNote?> GetNoteByIdAsync(Guid noteId)
    {
        Guard.AgainstEmptyGuid(noteId);
        return await noteRepository.GetByIdAsync(noteId);
    }

    public async Task<SimpleNote> CreateNoteAsync(NoteCreateDto dto, Guid authorId)
    {
        Guard.AgainstNull(dto);
        Guard.AgainstEmptyGuid(authorId);
        Guard.AgainstNullOrWhiteSpace(dto.Title);
        return await noteRepository.CreateAsync(dto.ToEntity(authorId));
    }

    public async Task<SimpleNote?> UpdateNoteAsync(Guid noteId, NoteUpdateDto dto)
    {
        Guard.AgainstEmptyGuid(noteId);
        Guard.AgainstNull(dto);

        var existing = await noteRepository.GetByIdAsync(noteId)
            ?? throw new NotFoundException($"Note {noteId} not found");

        if (dto.Title is not null) existing.Title = dto.Title;
        if (dto.Content is not null) existing.Content = dto.Content;
        if (dto.Tags is not null) existing.Tags = dto.Tags;
        existing.LastModified = dateTimeProvider.UtcNow.DateTime;

        return await noteRepository.UpdateAsync(existing);
    }

    public async Task<SimpleNote?> ToggleArchiveAsync(Guid noteId)
    {
        Guard.AgainstEmptyGuid(noteId);

        var existing = await noteRepository.GetByIdAsync(noteId)
            ?? throw new NotFoundException($"Note {noteId} not found");

        existing.IsArchived = !existing.IsArchived;
        existing.LastModified = dateTimeProvider.UtcNow.DateTime;

        return await noteRepository.UpdateAsync(existing);
    }

    public async Task<bool> DeleteNoteAsync(Guid noteId)
    {
        Guard.AgainstEmptyGuid(noteId);
        return await noteRepository.DeleteAsync(noteId);
    }

    public async Task<IEnumerable<FileNote>> GetAllFileNotesAsync(Guid spaceId, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstOutOfRange(page, 1, int.MaxValue);
        Guard.AgainstOutOfRange(pageSize, 1, MaxPageSize);
        return await fileNoteRepository.GetAllAsync(spaceId, page, pageSize);
    }

    public async Task<FileNote?> GetFileNoteByIdAsync(Guid fileId)
    {
        Guard.AgainstEmptyGuid(fileId);
        return await fileNoteRepository.GetByIdAsync(fileId);
    }

    public async Task<FileNote> UploadFileNoteAsync(FileNoteCreateDto dto, CancellationToken cancellationToken = default)
    {
        Guard.AgainstEmptyGuid(dto.SpaceId);
        Guard.AgainstNull(dto.File);
        Guard.AgainstNullOrWhiteSpace(dto.FileName);

        var storageUrl = await fileStorageService.UploadAsync(
            dto.File, dto.FileName, dto.ContentType, cancellationToken);

        var shortDto = new FileNoteShortDto
        {
            SpaceId = dto.SpaceId,
            FileName = dto.FileName,
            ContentType = dto.ContentType,
            FileSize = dto.FileSize,
            StorageUrl = storageUrl,
            Tags = dto.Tags
        };

        return await fileNoteRepository.CreateAsync(shortDto.ToEntity(dto.AuthorId));
    }

    public async Task<bool> DeleteFileNoteAsync(Guid fileId)
    {
        Guard.AgainstEmptyGuid(fileId);

        var fileNote = await fileNoteRepository.GetByIdAsync(fileId);
        if (fileNote is not null)
        {
            await fileStorageService.DeleteAsync(fileNote.StorageUrl);
            return await fileNoteRepository.DeleteAsync(fileId);
        }

        return false;
    }
}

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
    IDateTimeProvider dateTimeProvider,
    SpaceActivityLogHelper activityLogHelper) : INoteService
{
    private const int MaxPageSize = 100;

    public async Task<IEnumerable<SimpleNote>> GetAllNotesAsync(Guid spaceId, bool includeArchived, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > MaxPageSize) pageSize = 20;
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
        var created = await noteRepository.CreateAsync(dto.ToEntity(authorId));
        await activityLogHelper.LogNoteCreatedAsync(created.SpaceId, authorId, created.Id, created.Title);
        return created;
    }

    public async Task<SimpleNote?> UpdateNoteAsync(Guid noteId, NoteUpdateDto dto, Guid memberId)
    {
        Guard.AgainstEmptyGuid(noteId);
        Guard.AgainstNull(dto);

        var existing = await noteRepository.GetByIdAsync(noteId)
            ?? throw new NotFoundException($"Note {noteId} not found");

        if (dto.Title is not null) existing.Title = dto.Title;
        if (dto.Content is not null) existing.Content = dto.Content;
        if (dto.Tags is not null) existing.Tags = dto.Tags;
        if (dto.CategoryId.HasValue) existing.CategoryId = dto.CategoryId.Value;
        if (dto.SubgroupId.HasValue) existing.SubgroupId = dto.SubgroupId.Value;
        existing.LastModified = dateTimeProvider.UtcNow.UtcDateTime;

        var updated = await noteRepository.UpdateAsync(existing);
        if (updated is not null)
        {
            await activityLogHelper.LogNoteUpdatedAsync(updated.SpaceId, memberId, updated.Id, updated.Title);
        }
        return updated;
    }

    public async Task<SimpleNote?> ToggleArchiveAsync(Guid noteId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(noteId);

        var existing = await noteRepository.GetByIdAsync(noteId)
            ?? throw new NotFoundException($"Note {noteId} not found");

        existing.IsArchived = !existing.IsArchived;
        existing.LastModified = dateTimeProvider.UtcNow.UtcDateTime;

        var updated = await noteRepository.UpdateAsync(existing);
        if (updated is not null)
        {
            await activityLogHelper.LogNoteArchivedAsync(
                updated.SpaceId, memberId, updated.Id, updated.Title, updated.IsArchived);
        }
        return updated;
    }

    public async Task<bool> DeleteNoteAsync(Guid noteId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(noteId);
        var existing = await noteRepository.GetByIdAsync(noteId);
        var deleted = await noteRepository.DeleteAsync(noteId);
        if (deleted && existing is not null)
        {
            await activityLogHelper.LogNoteDeletedAsync(existing.SpaceId, memberId, existing.Id, existing.Title);
        }
        return deleted;
    }

    public async Task<IEnumerable<FileNote>> GetAllFileNotesAsync(Guid spaceId, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > MaxPageSize) pageSize = 20;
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

        var created = await fileNoteRepository.CreateAsync(shortDto.ToEntity(dto.AuthorId));
        await activityLogHelper.LogFileNoteUploadedAsync(created.SpaceId, dto.AuthorId, created.Id, created.FileName);
        return created;
    }

    public async Task<IEnumerable<SimpleNote>> GetNotesByCategoryAsync(Guid spaceId, Guid categoryId, bool includeArchived, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(categoryId);
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > MaxPageSize) pageSize = 20;
        return await noteRepository.GetByCategoryAsync(spaceId, categoryId, includeArchived, page, pageSize);
    }

    public async Task<IEnumerable<SimpleNote>> GetNotesBySubgroupAsync(Guid spaceId, Guid subgroupId, bool includeArchived, int page, int pageSize)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(subgroupId);
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > MaxPageSize) pageSize = 20;
        return await noteRepository.GetBySubgroupAsync(spaceId, subgroupId, includeArchived, page, pageSize);
    }

    public async Task<FileNote?> UpdateFileNoteAsync(Guid fileId, FileNoteUpdateDto dto, Guid memberId)
    {
        Guard.AgainstEmptyGuid(fileId);
        Guard.AgainstNull(dto);

        var existing = await fileNoteRepository.GetByIdAsync(fileId)
            ?? throw new NotFoundException($"File note {fileId} not found");

        if (dto.FileName is not null) existing.FileName = dto.FileName;
        if (dto.Tags is not null) existing.Tags = dto.Tags;
        if (dto.CategoryId.HasValue) existing.CategoryId = dto.CategoryId.Value;
        if (dto.SubgroupId.HasValue) existing.SubgroupId = dto.SubgroupId.Value;

        var updated = await fileNoteRepository.UpdateAsync(existing);
        if (updated is not null)
        {
            await activityLogHelper.LogFileNoteUploadedAsync(updated.SpaceId, memberId, updated.Id, updated.FileName);
        }
        return updated;
    }

    public async Task<bool> DeleteFileNoteAsync(Guid fileId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(fileId);

        var fileNote = await fileNoteRepository.GetByIdAsync(fileId);
        if (fileNote is not null)
        {
            await fileStorageService.DeleteAsync(fileNote.StorageUrl);
            var deleted = await fileNoteRepository.DeleteAsync(fileId);
            if (deleted)
            {
                await activityLogHelper.LogFileNoteDeletedAsync(fileNote.SpaceId, memberId, fileNote.Id, fileNote.FileName);
            }
            return deleted;
        }

        return false;
    }
}

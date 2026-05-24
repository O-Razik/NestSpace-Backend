using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IServices;

public interface INoteService
{
    Task<IEnumerable<SimpleNote>> GetAllNotesAsync(Guid spaceId, bool includeArchived, int page, int pageSize);
    Task<SimpleNote?> GetNoteByIdAsync(Guid noteId);
    Task<SimpleNote> CreateNoteAsync(NoteCreateDto dto, Guid authorId);
    Task<SimpleNote?> UpdateNoteAsync(Guid noteId, NoteUpdateDto dto, Guid memberId);
    Task<SimpleNote?> ToggleArchiveAsync(Guid noteId, Guid memberId);
    Task<bool> DeleteNoteAsync(Guid noteId, Guid memberId);
    Task<IEnumerable<SimpleNote>> GetNotesByCategoryAsync(Guid spaceId, Guid categoryId, bool includeArchived, int page, int pageSize);
    Task<IEnumerable<SimpleNote>> GetNotesBySubgroupAsync(Guid spaceId, Guid subgroupId, bool includeArchived, int page, int pageSize);

    Task<IEnumerable<FileNote>> GetAllFileNotesAsync(Guid spaceId, int page, int pageSize);
    Task<FileNote?> GetFileNoteByIdAsync(Guid fileId);
    Task<FileNote> UploadFileNoteAsync(FileNoteCreateDto dto, CancellationToken cancellationToken = default);
    Task<FileNote?> UpdateFileNoteAsync(Guid fileId, FileNoteUpdateDto dto, Guid memberId);
    Task<bool> DeleteFileNoteAsync(Guid fileId, Guid memberId);
}

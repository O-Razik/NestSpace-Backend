using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IRepositories;

public interface IFileNoteRepository
{
    Task<IEnumerable<FileNote>> GetAllAsync(Guid spaceId, int page, int pageSize);
    Task<FileNote?> GetByIdAsync(Guid fileId);
    Task<FileNote> CreateAsync(FileNote fileNote);
    Task<FileNote?> UpdateAsync(FileNote fileNote);
    Task<bool> DeleteAsync(Guid fileId);
    Task<bool> DeleteBySpaceIdAsync(Guid spaceId);
}

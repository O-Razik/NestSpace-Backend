using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IRepositories;

public interface ISimpleNoteRepository
{
    Task<IEnumerable<SimpleNote>> GetAllAsync(Guid spaceId, bool includeArchived, int page, int pageSize);
    Task<SimpleNote?> GetByIdAsync(Guid noteId);
    Task<SimpleNote> CreateAsync(SimpleNote simpleNote);
    Task<SimpleNote?> UpdateAsync(SimpleNote simpleNote);
    Task<bool> DeleteAsync(Guid noteId);
    Task<bool> DeleteBySpaceIdAsync(Guid spaceId);
}

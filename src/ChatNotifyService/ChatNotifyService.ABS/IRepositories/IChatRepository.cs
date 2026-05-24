using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IRepositories;

public interface IChatRepository
{
    Task<IEnumerable<Chat>> GetAllAsync(Guid spaceId, Guid memberId);
    
    Task<Chat?> GetByIdAsync(Guid chatId, Guid memberId);

    Task<Chat?> GetRawByIdAsync(Guid chatId);

    Task<Chat> CreateAsync(Chat chat);
    
    Task<Chat?> UpdateAsync(Chat chat);
    
    Task<bool> DeleteAsync(Guid spaceId, Guid chatId);
    
    Task<bool> DeleteBySpaceIdAsync(Guid spaceId);
}

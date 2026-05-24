

using ChatNotifyService.ABS.Models;

namespace ChatNotifyService.ABS.IRepositories;

public interface IChatMemberRepository
{
    Task<IEnumerable<ChatMember>> GetAllAsync(Guid chatId);

    Task<ChatMember?> GetByIdAsync(Guid chatId, Guid memberId);

    Task<ChatMember> AddMemberToChatAsync(Guid chatId, ChatMember addedMember);
    
    Task<ChatMember?> UpdateChatMemberAsync(Guid chatId, Guid memberId, ChatMember updatedMember);
    
    Task<bool> RemoveMemberFromChatAsync(Guid chatId, Guid memberId);
    
    Task<bool> RemoveMemberFromChatsBySpaceIdAsync(Guid spaceId, Guid memberId);
}

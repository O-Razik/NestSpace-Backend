using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;

namespace ChatNotifyService.BLL.Services;

public class ChatService(
    IChatRepository chatRepository,
    IChatMemberRepository memberRepository,
    IChatNotificationService notificationService,
    SpaceActivityLogHelper activityLogHelper) : IChatService
{
    public async Task<IEnumerable<Chat>> GetAllChatsAsync(Guid spaceId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(memberId);
        return await chatRepository.GetAllAsync(spaceId, memberId);
    }

    public async Task<Chat?> GetChatByIdAsync(Guid chatId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstEmptyGuid(memberId);
        return await chatRepository.GetByIdAsync(chatId, memberId);
    }

    public async Task<Chat> CreateChatAsync(ChatCreateDto chat)
    {
        Guard.AgainstNull(chat);
        var created = await chatRepository.CreateAsync(chat.ToEntity());

        var initiatorId = chat.Members.FirstOrDefault()?.MemberId ?? Guid.Empty;
        await activityLogHelper.LogChatCreatedAsync(created.SpaceId, initiatorId, created.Id, created.Name);
        await notificationService.NotifyChatUpdatedAsync(created.ToDto());

        return created;
    }

    public async Task<Chat?> UpdateChatAsync(Chat updatedChat, Guid memberId)
    {
        Guard.AgainstNull(updatedChat);
        Guard.AgainstEmptyGuid(updatedChat.Id);

        var updated = await chatRepository.UpdateAsync(updatedChat);

        if (updated is not null)
        {
            await notificationService.NotifyChatUpdatedAsync(updated.ToDto());
            await activityLogHelper.LogChatUpdatedAsync(updated.SpaceId, memberId, updated.Id, updated.Name);
        }

        return updated;
    }

    public async Task<bool> DeleteChatAsync(Guid chatId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstEmptyGuid(memberId);

        var chat = await chatRepository.GetByIdAsync(chatId, memberId);
        Guard.AgainstNull(chat);

        var deleted = await chatRepository.DeleteAsync(chat.SpaceId, chat.Id);

        if (deleted)
        {
            await notificationService.NotifyChatDeletedAsync(chatId);
            await activityLogHelper.LogChatDeletedAsync(chat.SpaceId, memberId, chat.Id, chat.Name);
        }

        return deleted;
    }
    
    public async Task<bool> DeleteChatsBySpaceIdAsync(Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        
        var deleted =  await chatRepository.DeleteBySpaceIdAsync(spaceId);
        
        if(deleted)
        {
            await notificationService.NotifyChatsDeletedBySpaceIdAsync(spaceId);
            await activityLogHelper.DeleteAllLogsAsync(spaceId);
        }
        
        return deleted;
    }

    public async Task<IEnumerable<ChatMember>> GetChatMembersAsync(Guid spaceId, Guid chatId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(chatId);
        return await memberRepository.GetAllAsync(chatId);
    }

    public async Task<ChatMember?> GetChatMemberAsync(Guid chatId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstEmptyGuid(memberId);
        return await memberRepository.GetByIdAsync(chatId, memberId);
    }

    public async Task<ChatMember> AddMemberToChatAsync(MemberDtoShort chatMember)
    {
        Guard.AgainstNull(chatMember);
        Guard.AgainstEmptyGuid(chatMember.ChatId);
        Guard.AgainstEmptyGuid(chatMember.MemberId);
        var member = await memberRepository.AddMemberToChatAsync(chatMember.ChatId, chatMember.ToEntity());
        await notificationService.NotifyMemberAddedAsync(chatMember.ChatId, member.ToDto());
        return member;
    }

    public async Task<ChatMember?> UpdateChatMemberAsync(MemberDtoShort updatedChatMember)
    {
        Guard.AgainstNull(updatedChatMember);
        Guard.AgainstEmptyGuid(updatedChatMember.ChatId);
        Guard.AgainstEmptyGuid(updatedChatMember.MemberId);
        
        var updated = await memberRepository
            .UpdateChatMemberAsync(updatedChatMember.ChatId, updatedChatMember.MemberId, updatedChatMember.ToEntity());
        return updated;
    }

    public async Task<bool> RemoveMemberFromChatAsync(Guid chatId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstEmptyGuid(memberId);
        
        var removed = await memberRepository.RemoveMemberFromChatAsync(chatId, memberId);
        if (removed)
        {
            await notificationService.NotifyMemberRemovedAsync(chatId, memberId);
        }

        return removed;
    }

    public async Task<bool> RemoveMemberFromChatsAsync(Guid spaceId, Guid memberId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(memberId);
        
        var removed = await memberRepository.RemoveMemberFromChatsBySpaceIdAsync(spaceId, memberId);
        return removed;
    }
}

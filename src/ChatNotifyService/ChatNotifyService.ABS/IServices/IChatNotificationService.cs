using ChatNotifyService.ABS.Dtos;

namespace ChatNotifyService.ABS.IServices;

public interface IChatNotificationService
{
    Task NotifyMessageSentAsync(MessageDtoShort message);
    Task NotifyMessageEditedAsync(MessageDtoShort message);
    Task NotifyMessageDeletedAsync(Guid chatId, Guid messageId);
    Task NotifyMessageReadAsync(Guid chatId, Guid messageId, Guid readerId);

    Task NotifyChatUpdatedAsync(ChatDto chat);
    Task NotifyChatDeletedAsync(Guid chatId);

    Task NotifyMemberAddedAsync(Guid chatId, MemberDto member);
    Task NotifyMemberRemovedAsync(Guid chatId, Guid memberId);

    Task NotifyChatsDeletedBySpaceIdAsync(Guid spaceId);
}

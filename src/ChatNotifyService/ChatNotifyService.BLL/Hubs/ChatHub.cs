using ChatNotifyService.BLL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ChatNotifyService.BLL.Hubs;

[Authorize]
public class ChatHub : Hub
{
    public async Task JoinChatAsync(Guid chatId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, chatId.ToString());
    }

    public async Task LeaveChatAsync(Guid chatId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, chatId.ToString());
    }

    public async Task NotifyTypingAsync(Guid chatId)
    {
        Guard.AgainstEmptyGuid(chatId);
        var userId = Context.UserIdentifier;
        Guard.AgainstNullOrEmpty(userId);
        await Clients.OthersInGroup(chatId.ToString())
            .SendAsync("UserTyping", new { chatId, userId });
    }
}

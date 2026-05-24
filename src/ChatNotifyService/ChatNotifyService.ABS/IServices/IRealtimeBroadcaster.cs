using ChatNotifyService.ABS.Models;
using NestSpace.Contracts.Events.Space;

namespace ChatNotifyService.ABS.IServices;

public interface IRealtimeBroadcaster
{
    Task BroadcastSpaceActivityAsync(SpaceActivityLogEvent evt);

    Task BroadcastChatMessageAsync(Chat chat, Message message);
}

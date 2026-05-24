using ChatNotifyService.ABS.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ChatNotifyService.BLL.Hubs;

/// <summary>
/// Dedicated hub for tracking user presence inside spaces. Each connection joins one
/// or more spaces via <see cref="JoinSpacePresenceAsync"/>; the tracker keeps a per-space
/// set of online users so disconnects (browser close, network drop) automatically
/// broadcast UserOffline to every space the user was in.
/// </summary>
[Authorize]
public class PresenceHub(IPresenceTracker presence) : Hub
{
    /// <summary>
    /// Joins the presence group for a space and broadcasts UserOnline to other members.
    /// Returns the current online roster to the caller via SpaceOnlineUsers.
    /// </summary>
    public async Task JoinSpacePresenceAsync(Guid spaceId)
    {
        var userId = Context.UserIdentifier;
        if (string.IsNullOrEmpty(userId) || spaceId == Guid.Empty) return;

        var group = PresenceGroup(spaceId);
        await Groups.AddToGroupAsync(Context.ConnectionId, group);
        var onlineUsers = presence.AddUser(spaceId.ToString(), userId);

        await Clients.OthersInGroup(group)
            .SendAsync("UserOnline", new { spaceId, userId });

        await Clients.Caller
            .SendAsync("SpaceOnlineUsers", new { spaceId, onlineUsers });
    }

    public async Task LeaveSpacePresenceAsync(Guid spaceId)
    {
        var userId = Context.UserIdentifier;
        if (string.IsNullOrEmpty(userId) || spaceId == Guid.Empty) return;

        var group = PresenceGroup(spaceId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, group);
        presence.RemoveUser(spaceId.ToString(), userId);

        await Clients.OthersInGroup(group)
            .SendAsync("UserOffline", new { spaceId, userId });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.UserIdentifier;
        if (!string.IsNullOrEmpty(userId))
        {
            var affectedSpaces = presence.RemoveUserFromAll(userId);
            foreach (var spaceId in affectedSpaces)
            {
                await Clients.Group(PresenceGroup(spaceId))
                    .SendAsync("UserOffline", new { spaceId, userId });
            }
        }
        await base.OnDisconnectedAsync(exception);
    }

    private static string PresenceGroup(Guid spaceId) => $"presence:{spaceId}";
    private static string PresenceGroup(string spaceId) => $"presence:{spaceId}";
}

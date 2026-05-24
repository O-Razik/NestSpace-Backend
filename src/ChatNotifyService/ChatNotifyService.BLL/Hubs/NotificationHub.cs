using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ChatNotifyService.BLL.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    // User is automatically placed in their own group on connect
    // so the server can push to a specific user via group "user:{userId}"
    public override async Task OnConnectedAsync()
    {
        if (Context.UserIdentifier is not null)
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user:{Context.UserIdentifier}");

        await base.OnConnectedAsync();
    }
}

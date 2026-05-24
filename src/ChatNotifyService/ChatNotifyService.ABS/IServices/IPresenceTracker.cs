namespace ChatNotifyService.ABS.IServices;

public interface IPresenceTracker
{
    IReadOnlySet<string> AddUser(string spaceId, string userId);

    IReadOnlySet<string> RemoveUser(string spaceId, string userId);

    IReadOnlySet<string> RemoveUserFromAll(string userId);

    IReadOnlySet<string> GetOnlineUsers(string spaceId);
}

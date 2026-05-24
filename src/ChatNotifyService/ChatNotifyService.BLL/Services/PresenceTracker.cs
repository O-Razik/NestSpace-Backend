using System.Collections.Concurrent;
using ChatNotifyService.ABS.IServices;

namespace ChatNotifyService.BLL.Services;

public sealed class PresenceTracker : IPresenceTracker
{
    // spaceId → online userIds
    private readonly ConcurrentDictionary<string, HashSet<string>> _spaceUsers = new();
    // userId → joined spaceIds (reverse index for fast disconnect cleanup)
    private readonly ConcurrentDictionary<string, HashSet<string>> _userSpaces = new();
    private readonly object _lock = new();

    public IReadOnlySet<string> AddUser(string spaceId, string userId)
    {
        lock (_lock)
        {
            _spaceUsers.GetOrAdd(spaceId, _ => []).Add(userId);
            _userSpaces.GetOrAdd(userId, _ => []).Add(spaceId);
            return new HashSet<string>(_spaceUsers[spaceId]);
        }
    }

    public IReadOnlySet<string> RemoveUser(string spaceId, string userId)
    {
        lock (_lock)
        {
            if (_spaceUsers.TryGetValue(spaceId, out var users))
                users.Remove(userId);
            if (_userSpaces.TryGetValue(userId, out var spaces))
                spaces.Remove(spaceId);
            return new HashSet<string>(_spaceUsers.GetValueOrDefault(spaceId) ?? []);
        }
    }

    public IReadOnlySet<string> RemoveUserFromAll(string userId)
    {
        lock (_lock)
        {
            if (!_userSpaces.TryRemove(userId, out var spaces))
                return new HashSet<string>();

            foreach (var spaceId in spaces)
            {
                if (_spaceUsers.TryGetValue(spaceId, out var users))
                    users.Remove(userId);
            }
            return new HashSet<string>(spaces);
        }
    }

    public IReadOnlySet<string> GetOnlineUsers(string spaceId)
    {
        lock (_lock)
        {
            return _spaceUsers.TryGetValue(spaceId, out var users)
                ? new HashSet<string>(users)
                : new HashSet<string>();
        }
    }
}

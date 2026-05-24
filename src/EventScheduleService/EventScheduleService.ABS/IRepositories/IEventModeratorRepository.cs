using EventScheduleService.ABS.Models;

namespace EventScheduleService.ABS.IRepositories;

public interface IEventModeratorRepository
{
    Task AddAsync(Guid spaceId, Guid userId);

    Task UpsertAsync(Guid spaceId, Guid userId);

    Task<EventModerator?> ExistsAsync(Guid spaceId, Guid userId);

    Task<bool> DeleteAsync(Guid spaceId, Guid userId);

    Task<IReadOnlyList<Guid>> GetUserIdsBySpaceAsync(Guid spaceId);
}
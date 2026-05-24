using EventScheduleService.ABS.Models;

namespace EventScheduleService.ABS.IServices;

public interface IEventModeratorService
{
    Task AddAsync(Guid spaceId, Guid userId);

    Task UpsertAsync(Guid spaceId, Guid userId);

    Task<EventModerator?> ExistsAsync(Guid spaceId, Guid userId);

    Task<bool> DeleteAsync(Guid spaceId, Guid userId);
}

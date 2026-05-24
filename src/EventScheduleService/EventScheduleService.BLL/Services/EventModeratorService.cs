using EventScheduleService.ABS.IRepositories;
using EventScheduleService.ABS.IServices;
using EventScheduleService.ABS.Models;

namespace EventScheduleService.BLL.Services;

public class EventModeratorService(IEventModeratorRepository eventModeratorRepository) : IEventModeratorService
{
    public async Task AddAsync(Guid spaceId, Guid userId)
    {
        await eventModeratorRepository.AddAsync(spaceId, userId);
    }

    public async Task UpsertAsync(Guid spaceId, Guid userId)
    {
        await eventModeratorRepository.UpsertAsync(spaceId, userId);
    }

    public async Task<EventModerator?> ExistsAsync(Guid spaceId, Guid userId)
    {
        return await eventModeratorRepository.ExistsAsync(spaceId, userId);
    }

    public async Task<bool> DeleteAsync(Guid spaceId, Guid userId)
    {
        return await eventModeratorRepository.DeleteAsync(spaceId, userId);
    }
}

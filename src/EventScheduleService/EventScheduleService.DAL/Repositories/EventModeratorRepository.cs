using EventScheduleService.ABS.IRepositories;
using EventScheduleService.ABS.Models;
using EventScheduleService.DAL.Data;

namespace EventScheduleService.DAL.Repositories;

public class EventModeratorRepository(EventScheduleDbContext context) : IEventModeratorRepository
{
    public async Task AddAsync(Guid spaceId, Guid userId)
    {
        await context.EventModerators.AddAsync(new EventModerator
        {
            SpaceId = spaceId,
            UserId = userId
        });
        await context.SaveChangesAsync();
    }

    public async Task<EventModerator?> ExistsAsync(Guid spaceId, Guid userId)
    {
        return await context.EventModerators.FindAsync(spaceId, userId);
    }

    public async Task<bool> DeleteAsync(Guid spaceId, Guid userId)
    {
        var eventModerator = await context.EventModerators.FindAsync(spaceId, userId);
        if (eventModerator == null)
        {
            return false;
        }

        context.EventModerators.Remove(eventModerator);
        await context.SaveChangesAsync();
        return true;
    }
}
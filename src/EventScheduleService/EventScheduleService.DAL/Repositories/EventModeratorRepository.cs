using EventScheduleService.ABS.IRepositories;
using EventScheduleService.ABS.Models;
using EventScheduleService.DAL.Data;
using Microsoft.EntityFrameworkCore;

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

    public async Task UpsertAsync(Guid spaceId, Guid userId)
    {
        var existing = await context.EventModerators.FindAsync(spaceId, userId);
        if (existing != null)
        {
            return;
        }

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

    public async Task<IReadOnlyList<Guid>> GetUserIdsBySpaceAsync(Guid spaceId)
    {
        return await context.EventModerators
            .Where(m => m.SpaceId == spaceId)
            .Select(m => m.UserId)
            .ToListAsync();
    }
}

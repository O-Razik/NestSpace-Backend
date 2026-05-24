using EventScheduleService.ABS.IRepositories;
using EventScheduleService.ABS.Models;
using EventScheduleService.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace EventScheduleService.DAL.Repositories;

public class RegularEventRepository(EventScheduleDbContext context) : IRegularEventRepository
{
    public async Task<IEnumerable<RegularEvent>> GetAllBySpaceAsync(Guid spaceId)
    {
        return await context.RegularEvents
            .Where(re => re.SpaceId == spaceId)
            .Include(re => re.Tags)
            .Include(re => re.Category)
            .ToListAsync();
    }

    public async Task<RegularEvent?> GetByIdAsync(Guid regularEventId)
    {
        return await context.RegularEvents
            .Include(re => re.Tags)
            .Include(re => re.Category)
            .FirstOrDefaultAsync(re => re.Id == regularEventId);
    }

    public async Task<RegularEvent> AddAsync(RegularEvent newRegularEvent)
    {
        if (newRegularEvent.Id != Guid.Empty)
        {
            newRegularEvent.Id = Guid.NewGuid();
        }
        
        foreach (var tag in newRegularEvent.Tags)
        {
            context.Entry(tag).State = EntityState.Unchanged;
        }
        
        context.RegularEvents.Add(newRegularEvent);
        await context.SaveChangesAsync();
        return newRegularEvent;
    }

    public async Task<RegularEvent?> UpdateAsync(RegularEvent updatedRegularEvent)
    {
        var existingRegularEvent = await context.RegularEvents
            .Include(r => r.Tags)
            .FirstOrDefaultAsync(r => 
                r.Id == updatedRegularEvent.Id && 
                r.SpaceId == updatedRegularEvent.SpaceId);

        if (existingRegularEvent == null)
        {
            return null;
        }

        existingRegularEvent.Title         = updatedRegularEvent.Title;
        existingRegularEvent.Description   = updatedRegularEvent.Description;
        existingRegularEvent.SpaceId       = updatedRegularEvent.SpaceId;
        existingRegularEvent.Day           = updatedRegularEvent.Day;
        existingRegularEvent.Frequency     = updatedRegularEvent.Frequency;
        existingRegularEvent.CategoryId    = updatedRegularEvent.CategoryId;
        existingRegularEvent.SubgroupId    = updatedRegularEvent.SubgroupId;
        existingRegularEvent.StartTime     = updatedRegularEvent.StartTime;
        existingRegularEvent.Duration      = updatedRegularEvent.Duration;
        existingRegularEvent.ReferenceDate = updatedRegularEvent.ReferenceDate;

        var newTagIds = updatedRegularEvent.Tags
            .Select(t => t.Id).ToList();
        var existingTagIds = existingRegularEvent.Tags
            .Select(t => t.Id).ToList();

        var tagsToRemove = existingRegularEvent.Tags
            .Where(t => !newTagIds.Contains(t.Id))
            .ToList();

        foreach (var tag in tagsToRemove)
        {
            existingRegularEvent.Tags.Remove(tag);
        }

        var tagIdsToAdd = newTagIds
            .Where(newId => !existingTagIds.Contains(newId));

        foreach (var stub in tagIdsToAdd
                     .Select(tagId => new EventTag { Id = tagId }))
        {
            context.Entry(stub).State = EntityState.Unchanged;
            existingRegularEvent.Tags.Add(stub);
        }

        await context.SaveChangesAsync();
        return existingRegularEvent;
    }
    
    public async Task<bool> DeleteAsync(Guid regularEventId)
    {
        var regularEvent = await context.RegularEvents.FindAsync(regularEventId);
        if (regularEvent == null)
        {
            return false;
        }
        context.RegularEvents.Remove(regularEvent);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteBySpaceIdAsync(Guid spaceId)
    {
        var regularEvents = await context.RegularEvents
            .Where(re => re.SpaceId == spaceId)
            .ToListAsync();
        if (regularEvents.Count == 0)
        {
            return false;
        }
        context.RegularEvents.RemoveRange(regularEvents);
        await context.SaveChangesAsync();
        return true;
    }
}

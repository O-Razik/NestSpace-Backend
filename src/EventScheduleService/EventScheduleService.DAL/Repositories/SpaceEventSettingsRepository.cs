using EventScheduleService.ABS.IRepositories;
using EventScheduleService.ABS.Models;
using EventScheduleService.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace EventScheduleService.DAL.Repositories;

public class SpaceEventSettingsRepository(EventScheduleDbContext context) : ISpaceEventSettingsRepository
{
    public async Task<SpaceEventSettings?> GetBySpaceAsync(Guid spaceId)
    {
        return await context.SpaceEventSettings
            .FirstOrDefaultAsync(s => s.SpaceId == spaceId);
    }

    public async Task<SpaceEventSettings> UpsertAsync(SpaceEventSettings settings)
    {
        var existing = await context.SpaceEventSettings.FindAsync(settings.SpaceId);
        if (existing is null)
        {
            context.SpaceEventSettings.Add(settings);
        }
        else
        {
            existing.NumeratorWeekStart = settings.NumeratorWeekStart;
        }
        await context.SaveChangesAsync();
        return existing ?? settings;
    }
}

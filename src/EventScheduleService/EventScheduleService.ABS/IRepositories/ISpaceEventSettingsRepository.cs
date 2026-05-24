using EventScheduleService.ABS.Models;

namespace EventScheduleService.ABS.IRepositories;

public interface ISpaceEventSettingsRepository
{
    Task<SpaceEventSettings?> GetBySpaceAsync(Guid spaceId);

    Task<SpaceEventSettings> UpsertAsync(SpaceEventSettings settings);
}

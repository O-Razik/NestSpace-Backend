using EventScheduleService.ABS.Dtos;

namespace EventScheduleService.ABS.IServices;

public interface ISpaceEventSettingsService
{
    Task<SpaceEventSettingsDto?> GetBySpaceAsync(Guid spaceId);

    Task<SpaceEventSettingsDto> UpsertAsync(UpdateSpaceEventSettingsDto dto);
}

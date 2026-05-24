using EventScheduleService.ABS.Dtos;
using EventScheduleService.ABS.IRepositories;
using EventScheduleService.ABS.IServices;
using EventScheduleService.ABS.Models;
using NestSpace.Contracts.Json;

namespace EventScheduleService.BLL.Services;

public class SpaceEventSettingsService(ISpaceEventSettingsRepository repository) : ISpaceEventSettingsService
{
    public async Task<SpaceEventSettingsDto?> GetBySpaceAsync(Guid spaceId)
    {
        var settings = await repository.GetBySpaceAsync(spaceId);
        return settings is null ? null : new SpaceEventSettingsDto
        {
            SpaceId = settings.SpaceId,
            NumeratorWeekStart = settings.NumeratorWeekStart.ToUtcOffset()
        };
    }

    public async Task<SpaceEventSettingsDto> UpsertAsync(UpdateSpaceEventSettingsDto dto)
    {
        var entity = new SpaceEventSettings
        {
            SpaceId = dto.SpaceId,
            NumeratorWeekStart = dto.NumeratorWeekStart.ToUtcDateTime()
        };
        var result = await repository.UpsertAsync(entity);
        return new SpaceEventSettingsDto
        {
            SpaceId = result.SpaceId,
            NumeratorWeekStart = result.NumeratorWeekStart
        };
    }
}

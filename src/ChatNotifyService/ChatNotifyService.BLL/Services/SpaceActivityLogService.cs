using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Localization;
using ChatNotifyService.BLL.Mappers;

namespace ChatNotifyService.BLL.Services;

public class SpaceActivityLogService(
    ISpaceActivityLogRepository repository,
    IDateTimeProvider dateTimeProvider,
    ITranslator translator) :
    ISpaceActivityLogService
{
    public async Task<IEnumerable<SpaceActivityLogDto>> GetActivityLogsBySpaceAsync(Guid spaceId, int limit, int offset)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstNegative(offset);
        Guard.AgainstNegativeOrZero(limit);
        var logs = await repository.GetActivityLogsBySpaceAsync(spaceId, limit, offset);
        return logs.Select(l => l.ToDto(translator));
    }

    public async Task<SpaceActivityLog> CreateActivityLogAsync(SpaceActivityLogCreateDto newActivityLog)
    {
        Guard.AgainstNull(newActivityLog);
        return await repository.CreateActivityLogAsync(
            newActivityLog.ToEntity(dateTimeProvider.UtcNow.UtcDateTime));
    }

    public async Task<bool> DeleteActivityLogsBySpaceIdAsync(Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        return await repository.DeleteActivityLogsBySpaceIdAsync(spaceId);
    }
}

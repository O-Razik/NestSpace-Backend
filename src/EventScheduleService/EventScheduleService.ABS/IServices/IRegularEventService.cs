using EventScheduleService.ABS.Dtos;
using EventScheduleService.ABS.Models;

namespace EventScheduleService.ABS.IServices;

public interface IRegularEventService
{
    Task<IEnumerable<RegularEvent>> GetRegularEventsBySpaceAsync(Guid spaceId);

    Task<RegularEvent?> GetRegularEventByIdAsync(Guid regularEventId);

    Task<RegularEvent> CreateRegularEventAsync(RegularEventCreateDto newRegularEvent, Guid initiatorId);

    Task<RegularEvent?> UpdateRegularEventAsync(RegularEvent updatedRegularEvent, Guid initiatorId);

    Task<bool> DeleteRegularEventAsync(Guid regularEventId, Guid initiatorId);

    Task<bool> DeleteRegularEventsBySpaceIdAsync(Guid spaceId);
}

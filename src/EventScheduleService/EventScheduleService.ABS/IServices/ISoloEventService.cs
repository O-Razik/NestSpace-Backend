using EventScheduleService.ABS.Dtos;
using EventScheduleService.ABS.Models;

namespace EventScheduleService.ABS.IServices;

public interface ISoloEventService
{
    Task<IEnumerable<SoloEvent>> GetSoloEventsBySpaceAsync(Guid spaceId);

    Task<IEnumerable<SoloEventDto>> GetOccurrencesAsync(Guid spaceId, DateTimeOffset from, DateTimeOffset to);

    Task<SoloEvent?> GetSoloEventByIdAsync(Guid soloEventId);

    Task<SoloEvent> CreateSoloEventAsync(SoloEventCreateDto newSoloEvent, Guid initiatorId);

    Task<SoloEvent?> UpdateSoloEventAsync(SoloEvent updatedSoloEvent, Guid initiatorId);

    Task<bool> DeleteSoloEventAsync(Guid soloEventId, Guid initiatorId);

    Task<bool> DeleteSoloEventsBySpaceIdAsync(Guid spaceId);
}

using EventScheduleService.ABS.Dtos;
using EventScheduleService.ABS.IHelpers;
using EventScheduleService.ABS.Models;
using EventScheduleService.ABS.IRepositories;
using EventScheduleService.ABS.IServices;
using EventScheduleService.BLL.RabbitMQ;
using EventScheduleService.BLL.RabbitMQ.Helpers;
using NestSpace.Contracts.Enums;
using NestSpace.Contracts.Messaging;

namespace EventScheduleService.BLL.Services;

public class SoloEventService(
    ISoloEventRepository soloEventRepository,
    SpaceLogPublish logPublish,
    IEventPublisher eventPublisher,
    IDateTimeProvider dateTimeProvider,
    IEntityMapper<SoloEvent, SoloEventCreateDto> createMapper,
    IMapper<SoloEvent, SoloEventDto> mapper) : ISoloEventService
{
    public async Task<IEnumerable<SoloEvent>> GetSoloEventsBySpaceAsync(Guid spaceId)
    {
        return await soloEventRepository.GetBySpaceAsync(spaceId);
    }

    public async Task<IEnumerable<SoloEventDto>> GetOccurrencesAsync(Guid spaceId, DateTimeOffset from, DateTimeOffset to)
    {
        var all = await soloEventRepository.GetBySpaceAsync(spaceId);
        var fromUtc = from.UtcDateTime;
        var toUtc = to.UtcDateTime;
        var result = new List<SoloEventDto>();

        foreach (var ev in all)
        {
            if (!ev.IsYearly)
            {
                if (ev.StartDate.Date <= toUtc.Date && ev.EndDate.Date >= fromUtc.Date)
                    result.Add(mapper.ToDto(ev));
            }
            else
            {
                result.AddRange(ProjectYearlyOccurrences(ev, fromUtc, toUtc));
            }
        }

        return result;
    }

    private IEnumerable<SoloEventDto> ProjectYearlyOccurrences(SoloEvent ev, DateTime fromUtc, DateTime toUtc)
    {
        var baseDto = mapper.ToDto(ev);
        var duration = ev.EndDate - ev.StartDate;
        var month = ev.StartDate.Month;
        var day = ev.StartDate.Day;

        for (var year = fromUtc.Year; year <= toUtc.Year; year++)
        {
            if (month == 2 && day == 29 && !DateTime.IsLeapYear(year))
                continue;

            var projectedStart = new DateTime(year, month, day,
                ev.StartDate.Hour, ev.StartDate.Minute, ev.StartDate.Second, ev.StartDate.Kind);
            var projectedEnd = projectedStart + duration;

            if (projectedStart.Date > toUtc.Date || projectedEnd.Date < fromUtc.Date)
                continue;

            yield return new SoloEventDto
            {
                Id          = baseDto.Id,
                SpaceId     = baseDto.SpaceId,
                CategoryId  = baseDto.CategoryId,
                SubgroupId  = baseDto.SubgroupId,
                Title       = baseDto.Title,
                Description = baseDto.Description,
                StartDate   = new DateTimeOffset(DateTime.SpecifyKind(projectedStart, DateTimeKind.Utc)),
                EndDate     = new DateTimeOffset(DateTime.SpecifyKind(projectedEnd, DateTimeKind.Utc)),
                IsYearly    = true,
                Tags        = baseDto.Tags
            };
        }
    }

    public async Task<SoloEvent?> GetSoloEventByIdAsync(Guid soloEventId)
    {
        return await soloEventRepository.GetByIdAsync(soloEventId);
    }

    public async Task<SoloEvent> CreateSoloEventAsync(SoloEventCreateDto newSoloEvent, Guid initiatorId)
    {
        var result = await soloEventRepository.AddAsync(createMapper.ToEntity(newSoloEvent));

        await logPublish.PublishSpaceActivityLogAsync(
            newSoloEvent.SpaceId, initiatorId,
            ActivityLogType.SoloEventCreated,
            new Dictionary<string, string>
            {
                ["title"]   = newSoloEvent.Title,
                ["eventId"] = result.Id.ToString()
            });

        await eventPublisher.PublishAsync(
            result.ToCreatedEvent(initiatorId, dateTimeProvider.UtcNow),
            routingKey: RoutingKeys.SoloEventCreated,
            exchangeName: Exchanges.Schedule);

        return result;
    }

    public async Task<SoloEvent?> UpdateSoloEventAsync(SoloEvent updatedSoloEvent, Guid initiatorId)
    {
        var result = await soloEventRepository.UpdateAsync(updatedSoloEvent);

        if (result != null)
        {
            await logPublish.PublishSpaceActivityLogAsync(
                updatedSoloEvent.SpaceId, initiatorId,
                ActivityLogType.SoloEventUpdated,
                new Dictionary<string, string>
                {
                    ["title"]   = updatedSoloEvent.Title,
                    ["eventId"] = updatedSoloEvent.Id.ToString()
                });

            await eventPublisher.PublishAsync(
                result.ToUpdatedEvent(initiatorId, dateTimeProvider.UtcNow),
                routingKey: RoutingKeys.SoloEventUpdated,
                exchangeName: Exchanges.Schedule);
        }

        return result;
    }

    public async Task<bool> DeleteSoloEventAsync(Guid soloEventId, Guid initiatorId)
    {
        var existing = await soloEventRepository.GetByIdAsync(soloEventId);
        var result = await soloEventRepository.DeleteAsync(soloEventId);

        if (result && existing != null)
        {
            await logPublish.PublishSpaceActivityLogAsync(
                existing.SpaceId, initiatorId,
                ActivityLogType.SoloEventDeleted,
                new Dictionary<string, string>
                {
                    ["title"]   = existing.Title,
                    ["eventId"] = existing.Id.ToString()
                });

            await eventPublisher.PublishAsync(
                existing.ToDeletedEvent(initiatorId, dateTimeProvider.UtcNow),
                routingKey: RoutingKeys.SoloEventDeleted,
                exchangeName: Exchanges.Schedule);
        }

        return result;
    }

    public async Task<bool> DeleteSoloEventsBySpaceIdAsync(Guid spaceId)
    {
        return await soloEventRepository.DeleteBySpaceIdAsync(spaceId);
    }
}

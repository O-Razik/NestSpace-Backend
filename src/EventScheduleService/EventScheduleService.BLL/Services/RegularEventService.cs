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

public class RegularEventService(
    IRegularEventRepository regularEventRepository,
    SpaceLogPublish logPublish,
    IEventPublisher eventPublisher,
    IDateTimeProvider dateTimeProvider,
    IEntityMapper<RegularEvent, RegularEventCreateDto> createMapper) : IRegularEventService
{
    public async Task<IEnumerable<RegularEvent>> GetRegularEventsBySpaceAsync(Guid spaceId)
    {
        return await regularEventRepository.GetAllBySpaceAsync(spaceId);
    }

    public async Task<RegularEvent?> GetRegularEventByIdAsync(Guid regularEventId)
    {
        return await regularEventRepository.GetByIdAsync(regularEventId);
    }

    public async Task<RegularEvent> CreateRegularEventAsync(RegularEventCreateDto newRegularEvent, Guid initiatorId)
    {
        var result = await regularEventRepository.AddAsync(createMapper.ToEntity(newRegularEvent));

        await logPublish.PublishSpaceActivityLogAsync(
            newRegularEvent.SpaceId, initiatorId,
            ActivityLogType.RegularEventCreated,
            new Dictionary<string, string>
            {
                ["title"]   = newRegularEvent.Title,
                ["eventId"] = result.Id.ToString()
            });

        await eventPublisher.PublishAsync(
            result.ToCreatedEvent(initiatorId, dateTimeProvider.UtcNow),
            routingKey: RoutingKeys.RegularEventCreated,
            exchangeName: Exchanges.Schedule);

        return result;
    }

    public async Task<RegularEvent?> UpdateRegularEventAsync(RegularEvent updatedRegularEvent, Guid initiatorId)
    {
        var result = await regularEventRepository.UpdateAsync(updatedRegularEvent);

        if (result != null)
        {
            await logPublish.PublishSpaceActivityLogAsync(
                updatedRegularEvent.SpaceId, initiatorId,
                ActivityLogType.RegularEventUpdated,
                new Dictionary<string, string>
                {
                    ["title"]   = updatedRegularEvent.Title,
                    ["eventId"] = updatedRegularEvent.Id.ToString()
                });

            await eventPublisher.PublishAsync(
                result.ToUpdatedEvent(initiatorId, dateTimeProvider.UtcNow),
                routingKey: RoutingKeys.RegularEventUpdated,
                exchangeName: Exchanges.Schedule);
        }

        return result;
    }

    public async Task<bool> DeleteRegularEventAsync(Guid regularEventId, Guid initiatorId)
    {
        var existing = await regularEventRepository.GetByIdAsync(regularEventId);
        var result = await regularEventRepository.DeleteAsync(regularEventId);

        if (result && existing != null)
        {
            await logPublish.PublishSpaceActivityLogAsync(
                existing.SpaceId, initiatorId,
                ActivityLogType.RegularEventDeleted,
                new Dictionary<string, string>
                {
                    ["title"]   = existing.Title,
                    ["eventId"] = existing.Id.ToString()
                });

            await eventPublisher.PublishAsync(
                existing.ToDeletedEvent(initiatorId, dateTimeProvider.UtcNow),
                routingKey: RoutingKeys.RegularEventDeleted,
                exchangeName: Exchanges.Schedule);
        }

        return result;
    }

    public async Task<bool> DeleteRegularEventsBySpaceIdAsync(Guid spaceId)
    {
        return await regularEventRepository.DeleteBySpaceIdAsync(spaceId);
    }
}

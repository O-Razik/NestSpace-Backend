using EventScheduleService.ABS.Models;
using NestSpace.Contracts.Events.Schedule;

namespace EventScheduleService.BLL.RabbitMQ.Helpers;

public static class SoloEventRabbitMapper
{
    public static SoloEventCreatedEvent ToCreatedEvent(this SoloEvent e, Guid initiatorId, DateTimeOffset occurredAt) =>
        new()
        {
            EventId     = e.Id,
            SpaceId     = e.SpaceId,
            SubgroupId  = e.SubgroupId,
            CategoryId  = e.CategoryId,
            InitiatorId = initiatorId,
            Title       = e.Title,
            StartDate   = new DateTimeOffset(e.StartDate, TimeSpan.Zero),
            EndDate     = new DateTimeOffset(e.EndDate, TimeSpan.Zero),
            IsYearly    = e.IsYearly,
            OccurredAt  = occurredAt
        };

    public static SoloEventUpdatedEvent ToUpdatedEvent(this SoloEvent e, Guid initiatorId, DateTimeOffset occurredAt) =>
        new()
        {
            EventId     = e.Id,
            SpaceId     = e.SpaceId,
            SubgroupId  = e.SubgroupId,
            CategoryId  = e.CategoryId,
            InitiatorId = initiatorId,
            Title       = e.Title,
            StartDate   = new DateTimeOffset(e.StartDate, TimeSpan.Zero),
            EndDate     = new DateTimeOffset(e.EndDate, TimeSpan.Zero),
            IsYearly    = e.IsYearly,
            OccurredAt  = occurredAt
        };

    public static SoloEventDeletedEvent ToDeletedEvent(this SoloEvent e, Guid initiatorId, DateTimeOffset deletedAt) =>
        new()
        {
            EventId     = e.Id,
            SpaceId     = e.SpaceId,
            InitiatorId = initiatorId,
            DeletedAt   = deletedAt
        };
}

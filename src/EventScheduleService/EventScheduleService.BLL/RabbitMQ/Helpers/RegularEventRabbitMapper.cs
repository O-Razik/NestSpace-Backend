using EventScheduleService.ABS.Models;
using NestSpace.Contracts.Events.Schedule;

namespace EventScheduleService.BLL.RabbitMQ.Helpers;

public static class RegularEventRabbitMapper
{
    public static RegularEventCreatedEvent ToCreatedEvent(this RegularEvent e, Guid initiatorId, DateTimeOffset occurredAt) =>
        new()
        {
            EventId     = e.Id,
            SpaceId     = e.SpaceId,
            SubgroupId  = e.SubgroupId,
            CategoryId  = e.CategoryId,
            InitiatorId = initiatorId,
            Title       = e.Title,
            Day         = (int)e.Day,
            Frequency   = (int)e.Frequency,
            StartTime   = e.StartTime.ToString("HH:mm"),
            Duration    = e.Duration.ToString(@"hh\:mm"),
            TimeZone    = e.TimeZone.Value,
            OccurredAt  = occurredAt
        };

    public static RegularEventUpdatedEvent ToUpdatedEvent(this RegularEvent e, Guid initiatorId, DateTimeOffset occurredAt) =>
        new()
        {
            EventId     = e.Id,
            SpaceId     = e.SpaceId,
            SubgroupId  = e.SubgroupId,
            CategoryId  = e.CategoryId,
            InitiatorId = initiatorId,
            Title       = e.Title,
            Day         = (int)e.Day,
            Frequency   = (int)e.Frequency,
            StartTime   = e.StartTime.ToString("HH:mm"),
            Duration    = e.Duration.ToString(@"hh\:mm"),
            TimeZone    = e.TimeZone.Value,
            OccurredAt  = occurredAt
        };

    public static RegularEventDeletedEvent ToDeletedEvent(this RegularEvent e, Guid initiatorId, DateTimeOffset deletedAt) =>
        new()
        {
            EventId     = e.Id,
            SpaceId     = e.SpaceId,
            InitiatorId = initiatorId,
            DeletedAt   = deletedAt
        };
}

namespace NestSpace.Contracts.Events.Schedule;

public sealed class RegularEventUpdatedEvent
{
    public Guid EventId     { get; set; }
    public Guid SpaceId     { get; set; }
    public Guid? SubgroupId { get; set; }
    public Guid CategoryId  { get; set; }
    public Guid InitiatorId { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Day        { get; set; }
    public int Frequency  { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string Duration  { get; set; } = string.Empty;
    public string? TimeZone { get; set; }

    public DateTimeOffset OccurredAt { get; set; }
}

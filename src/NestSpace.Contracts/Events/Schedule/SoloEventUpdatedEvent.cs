namespace NestSpace.Contracts.Events.Schedule;

public sealed class SoloEventUpdatedEvent
{
    public Guid EventId     { get; set; }
    public Guid SpaceId     { get; set; }
    public Guid? SubgroupId { get; set; }
    public Guid CategoryId  { get; set; }
    public Guid InitiatorId { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate   { get; set; }
    public bool IsYearly { get; set; }

    public DateTimeOffset OccurredAt { get; set; }
}

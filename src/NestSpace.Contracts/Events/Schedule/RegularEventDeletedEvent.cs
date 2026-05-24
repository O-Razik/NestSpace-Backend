namespace NestSpace.Contracts.Events.Schedule;

public sealed class RegularEventDeletedEvent
{
    public Guid EventId     { get; set; }
    public Guid SpaceId     { get; set; }
    public Guid InitiatorId { get; set; }
    public DateTimeOffset DeletedAt { get; set; }
}

namespace NestSpace.Contracts.Events.Space;

public sealed class SpaceMemberRemovedEvent
{
    public Guid SpaceId { get; set; }
    public Guid UserId  { get; set; }
    public DateTimeOffset RemovedAt { get; set; }
}
